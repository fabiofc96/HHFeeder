using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ookii.Dialogs.WinForms;

namespace HHFeeder
{
    public partial class Form1 : Form
    {
        private List<string[]> _hands = new();          // lista de mãos separadas
        private int _currentHandIndex = 0;               // índice da mão atual
        private string _originalFile = "";               // arquivo selecionado
        private string _outputFolder = "";               // pasta de saída
        private string _outputFile = "";                 // caminho final do novo arquivo
        private bool _outputConfirmed = false;            // se o usuário já confirmou sobrescrever/append
        private TableForm? _tableWindow = null;           // janela simulada da mesa
        private bool _deferredLoadHands = false;          // adiar carregamento até o form estar pronto
        private bool _isCooldown = false;
        private System.Windows.Forms.Timer _cooldownTimer;
        private int _cooldownRemainingMs = 0;
        private const int COOLDOWN_MS = 1000;
        private string _btnAddHandOriginalText = "Adicionar Próxima Mão";

        public Form1()
        {
            InitializeComponent();

            LoadConfig();

            // garantir que LoadHands seja chamado apenas depois do handle criado
            this.Shown += Form1_Shown;

            // inicializar timer de cooldown para o botão Adicionar
            _cooldownTimer = new System.Windows.Forms.Timer();
            _cooldownTimer.Interval = 100; // tick a cada 100ms
            _cooldownTimer.Tick += CooldownTimer_Tick;
            // salvar texto original do botão (Designer já inicializou btnAddHand)
            try { _btnAddHandOriginalText = btnAddHand.Text; } catch { }
            // permitir ativação por Enter (tecla de atalho) sem mudar foco
            try { this.AcceptButton = btnAddHand; } catch { }
        }

        private void CooldownTimer_Tick(object? sender, EventArgs e)
        {
            _cooldownRemainingMs -= _cooldownTimer.Interval;
            if (_cooldownRemainingMs <= 0)
            {
                _cooldownTimer.Stop();
                _isCooldown = false;
            }
            else
            {
                // nothing visible during cooldown
            }
        }

        private void Form1_Shown(object? sender, EventArgs e)
        {
            if (_deferredLoadHands)
            {
                _deferredLoadHands = false;
                LoadHands();
            }
        }

        private string GetConfigPath()
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HHFeeder");
            try { Directory.CreateDirectory(dir); } catch { }
            return Path.Combine(dir, "config.json");
        }

        private class AppConfig
        {
            public string? LastHH { get; set; }
            public string? LastOutput { get; set; }
        }

        private void LoadConfig()
        {
            try
            {
                string path = GetConfigPath();
                if (!File.Exists(path))
                    return;

                var json = File.ReadAllText(path);
                var cfg = JsonSerializer.Deserialize<AppConfig>(json);
                if (cfg == null)
                    return;

                if (!string.IsNullOrEmpty(cfg.LastHH) && File.Exists(cfg.LastHH))
                {
                    _originalFile = cfg.LastHH;
                    txtHHPath.Text = _originalFile;
                    // adiar carregamento para quando o form estiver pronto (handle criado)
                    _deferredLoadHands = true;
                }

                if (!string.IsNullOrEmpty(cfg.LastOutput) && Directory.Exists(cfg.LastOutput))
                {
                    _outputFolder = cfg.LastOutput;
                    txtOutputPath.Text = _outputFolder;
                    if (!string.IsNullOrEmpty(_originalFile))
                    {
                        string fileName = Path.GetFileName(_originalFile);
                        _outputFile = Path.Combine(_outputFolder, fileName);
                        // caminho de saída armazenado (não exibido em label)
                    }
                }
            }
            catch { }
        }

        private void SaveConfig()
        {
            try
            {
                var cfg = new AppConfig { LastHH = _originalFile, LastOutput = _outputFolder };
                var json = JsonSerializer.Serialize(cfg);
                File.WriteAllText(GetConfigPath(), json);
            }
            catch { }
        }

        private void Log(string msg)
        {
            try
            {
                string path = Path.Combine(Path.GetTempPath(), "HHFeeder_debug.log");
                File.AppendAllText(path, DateTime.Now.ToString("o") + " " + msg + "\n");
            }
            catch { }
        }

        // ===============================
        // Selecionar Hand History
        // ===============================
        private void btnSelectHH_Click(object sender, EventArgs e)
        {
            var initialDir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            try
            {
                if (!string.IsNullOrEmpty(_originalFile) && File.Exists(_originalFile))
                {
                    var dir = Path.GetDirectoryName(_originalFile);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                        initialDir = dir;
                }
            }
            catch { }

            using var dialog = new OpenFileDialog
            {
                Title = "Selecionar Hand History",
                InitialDirectory = initialDir,
                Filter = "Hand History (*.txt;*.log)|*.txt;*.log|Todos os arquivos (*.*)|*.*",
                CheckFileExists = true,
                Multiselect = false
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                txtHHPath.Text = dialog.FileName;
                _originalFile = dialog.FileName;

                _outputConfirmed = false;

                SaveConfig();

                LoadHands();
            }
        }

        // ===============================
        // Iniciar (abre a mesa simulada)
        // ===============================
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_originalFile))
            {
                MessageBox.Show("Selecione um HandHistory primeiro.");
                return;
            }

            ShowTableWindow(Path.GetFileNameWithoutExtension(_originalFile));
        }

         // ===============================
         // Processar arquivo e separar mãos (executa leitura/processamento em background)
         // ===============================
         private void LoadHands()
         {
            if (string.IsNullOrEmpty(_originalFile))
                return;

            Task.Run(() =>
            {
                try
                {
                    var lines = File.ReadAllLines(_originalFile);
                    List<string[]> handsLocal = new();
                    List<string> current = new();

                    foreach (var line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                        {
                            if (current.Count > 0)
                            {
                                handsLocal.Add(current.ToArray());
                                current.Clear();
                            }
                        }
                        else
                        {
                            current.Add(line);
                        }
                    }

                    if (current.Count > 0)
                        handsLocal.Add(current.ToArray());

                    // extrair nome da mesa
                    string tableLine = lines.FirstOrDefault(l => l.Contains("Table"));

                    // atualizar UI no thread de UI
                    this.BeginInvoke(() =>
                    {
                        try
                        {
                            _hands = handsLocal;
                            _currentHandIndex = 0;
                            lblTotalHands.Text = $"Total de mãos: {_hands.Count}";
                            lblAddedHands.Text = "Adicionadas: 0";

                            if (!string.IsNullOrEmpty(tableLine))
                                lblTableName.Text = "Mesa: " + tableLine;

                            // preparar nome de saída (apenas se pasta de saída já estiver selecionada)
                            if (!string.IsNullOrEmpty(_outputFolder))
                            {
                                string fileName = Path.GetFileName(_originalFile);
                                _outputFile = Path.Combine(_outputFolder, fileName);

                                if (!_outputConfirmed)
                                    PrepareOutputFile(revertOnCancel: false);

                    if (!string.IsNullOrEmpty(_outputFile))
                        ;
                            }

                            // atualizar label de "Próxima Mão" com as cartas do próximo hand (se disponíveis)
                            UpdateNextHandCardsLabel();

                            // atualizar a janela da mesa, se aberta, com as mãos já adicionadas (nenhuma no carregamento)
                            if (_tableWindow != null && !_tableWindow.IsDisposed)
                                _tableWindow.SetHands(_hands.Take(_currentHandIndex));
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Erro ao atualizar UI: " + ex.Message);
                        }
                    });
                }
                catch (Exception ex)
                {
                    // mostrar mensagem com o texto original traduzido
                    this.BeginInvoke(() => MessageBox.Show("Erro ao carregar HH: " + ex.Message));
                }
            });
        }

        // ===============================
        // Selecionar Pasta de Saída
        // ===============================
        private void btnSelectOutput_Click(object sender, EventArgs e)
        {
            using var dialog = new VistaFolderBrowserDialog
            {
                Description = "Selecione a pasta de saída",
                UseDescriptionForTitle = true,
                SelectedPath = Directory.Exists(_outputFolder)
                    ? _outputFolder
                    : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                txtOutputPath.Text = dialog.SelectedPath;
                _outputFolder = dialog.SelectedPath;

                _outputConfirmed = false;

                SaveConfig();

                    if (!string.IsNullOrEmpty(_originalFile))
                {
                    string fileName = Path.GetFileName(_originalFile);
                    _outputFile = Path.Combine(_outputFolder, fileName);

                    bool ok = PrepareOutputFile(revertOnCancel: true);
                    if (!ok)
                        return;

                }
            }
        }

        // ===============================
        // Adicionar próxima mão
        // ===============================
        private void btnAddHand_Click(object sender, EventArgs e)
        {
            // validações iniciais
            if (_hands.Count == 0)
            {
                MessageBox.Show("Carregue um HandHistory primeiro!");
                return;
            }

            if (string.IsNullOrEmpty(_outputFolder) || string.IsNullOrEmpty(_outputFile))
            {
                MessageBox.Show("Selecione a pasta de saída!");
                return;
            }

            if (_currentHandIndex >= _hands.Count)
            {
                MessageBox.Show("Todas as mãos já foram adicionadas!");
                return;
            }

            // aplicar cooldown: se em cooldown, ignorar
            if (_isCooldown)
                return;

            // iniciar cooldown de COOLDOWN_MS
            _isCooldown = true;
            _cooldownRemainingMs = COOLDOWN_MS;
            _cooldownTimer.Start();

            try
            {
                // proceder com adição após iniciar cooldown
                File.AppendAllLines(_outputFile, _hands[_currentHandIndex]);
                File.AppendAllText(_outputFile, Environment.NewLine);

                // incrementar o índice baseado em zero para a próxima mão
                _currentHandIndex++;

                // atualizar rótulos: mãos adicionadas iguala o índice atual
                lblAddedHands.Text = $"Adicionadas: {_currentHandIndex}";

                // atualizar label de "Mão" para a próxima mão
                UpdateNextHandCardsLabel();

                // atualizar janela da mesa, adicionando a mão recém-appended
                if (_tableWindow != null && !_tableWindow.IsDisposed)
                {
                    // a mão adicionada foi a anterior ao índice atual
                    var addedIndex = _currentHandIndex - 1;
                    if (addedIndex >= 0 && addedIndex < _hands.Count)
                        _tableWindow.AddHand(_hands[addedIndex]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao escrever arquivo: " + ex.Message);
            }
            finally
            {
                // não reabilitar o botão imediatamente; cooldownTimer cuidará disso
            }
        }

        // Preparar o caminho do arquivo de saída e perguntar ao usuário o que fazer se o arquivo existir.
        // Se revertOnCancel for verdadeiro e o usuário cancelar, a seleção é revertida no chamador.
        private bool PrepareOutputFile(bool revertOnCancel)
        {
            if (string.IsNullOrEmpty(_originalFile) || string.IsNullOrEmpty(_outputFolder))
                return true; // nada a fazer

            string fileName = Path.GetFileName(_originalFile);
            _outputFile = Path.Combine(_outputFolder, fileName);

            if (File.Exists(_outputFile))
            {
                var result = MessageBox.Show(
                    "O arquivo de saída já existe:\n" + _outputFile + "\n\nDeseja sobrescrever?\nSim = Sobrescrever\nNão = Adicionar ao arquivo existente\nCancelar = Cancelar",
                    "Arquivo existe",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button3);

                    if (result == DialogResult.Yes)
                {
                    try
                    {
                        File.WriteAllText(_outputFile, string.Empty);
                        _outputConfirmed = true;
                        return true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Não foi possível sobrescrever o arquivo: " + ex.Message);
                        if (revertOnCancel)
                        {
                            _outputFolder = string.Empty;
                            txtOutputPath.Text = string.Empty;
                            _outputFile = string.Empty;
                        }
                        return false;
                    }
                }
                else if (result == DialogResult.No)
                {
                    // adicionar ao existente
                    _outputConfirmed = true;
                    return true;
                }
                else // Cancelar
                {
                    if (revertOnCancel)
                    {
                        _outputFolder = string.Empty;
                        txtOutputPath.Text = string.Empty;
                        _outputFile = string.Empty;
                    }
                    return false;
                }
            }
            else
            {
                // o arquivo ainda não existe, OK para criar mais tarde
                _outputConfirmed = true;
                return true;
            }
        }

        private void ShowTableWindow(string title)
        {
            try
            {
                // se já existe, apenas trazer para frente
                if (_tableWindow != null && !_tableWindow.IsDisposed)
                {
                    if (this.InvokeRequired)
                    {
                        this.BeginInvoke(new Action(() =>
                        {
                            if (_tableWindow == null || _tableWindow.IsDisposed) return;
                            if (!_tableWindow.Visible) _tableWindow.Show();
                            _tableWindow.SetHands(_hands.Take(_currentHandIndex));
                            _tableWindow.WindowState = FormWindowState.Normal;
                            _tableWindow.Activate();
                            _tableWindow.BringToFront();
                        }));
                    }
                    else
                    {
                        if (!_tableWindow.Visible) _tableWindow.Show();
                        _tableWindow.SetHands(_hands.Take(_currentHandIndex));
                        _tableWindow.WindowState = FormWindowState.Normal;
                        _tableWindow.Activate();
                        _tableWindow.BringToFront();
                    }
                    return;
                }

                _tableWindow = new TableForm(title + " - PokerStars");
                if (this.InvokeRequired)
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        if (_tableWindow != null && !_tableWindow.IsDisposed)
                        {
                            _tableWindow.Show();
                            _tableWindow.SetHands(_hands.Take(_currentHandIndex));
                            _tableWindow.Activate();
                        }
                    }));
                }
                else
                {
                    if (_tableWindow != null && !_tableWindow.IsDisposed)
                    {
                        _tableWindow.Show();
                        _tableWindow.SetHands(_hands.Take(_currentHandIndex));
                        _tableWindow.Activate();
                    }
                }
            }
            catch
            {
                // ignorar erros de UI menores
            }
        }

        // Extrai as cartas do jogador na mão informada (linha "Dealt to <nome> [c1 c2]")
        private string? GetHoleCardsFromHand(string[] hand)
        {
            foreach (var line in hand)
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith("Dealt to ", StringComparison.OrdinalIgnoreCase))
                {
                    int start = trimmed.IndexOf('[');
                    int end = trimmed.IndexOf(']');
                    if (start >= 0 && end > start)
                    {
                        var cards = trimmed.Substring(start + 1, end - start - 1).Trim();
                        return cards;
                    }
                }
            }
            return null;
        }

        private void UpdateNextHandCardsLabel()
        {
            try
            {
                    if (_hands == null || _hands.Count == 0)
                {
                    lblCurrentHandCards.Text = "Mão atual: -";
                    lblNextHandCards.Text = "Próxima Mão: -";
                    return;
                }

                // Mão atual: última gravada
                if (_currentHandIndex - 1 >= 0 && _currentHandIndex - 1 < _hands.Count)
                {
                    var lastCards = GetHoleCardsFromHand(_hands[_currentHandIndex - 1]);
                    lblCurrentHandCards.Text = !string.IsNullOrEmpty(lastCards) ? "Mão atual: " + lastCards : "Mão atual: -";
                }
                else
                {
                    lblCurrentHandCards.Text = "Mão atual: -";
                }

                // Próxima Mão: a próxima a ser gravada (índice _currentHandIndex)
                if (_currentHandIndex >= 0 && _currentHandIndex < _hands.Count)
                {
                    var nextCards = GetHoleCardsFromHand(_hands[_currentHandIndex]);
                    lblNextHandCards.Text = !string.IsNullOrEmpty(nextCards) ? "Próxima Mão: " + nextCards : "Próxima Mão: -";
                }
                else
                {
                    lblNextHandCards.Text = "Próxima Mão: -";
                }
            }
                catch
            {
                lblNextHandCards.Text = "Próxima Mão: -";
            }
        }

        // ===============================
        // Restart: limpa arquivo de saída e reseta estado
        // ===============================
        private void btnRestart_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_outputFile) || string.IsNullOrEmpty(_outputFolder))
            {
                MessageBox.Show("Nenhum arquivo de saída configurado.");
                return;
            }

            try
            {
                // sobrescrever arquivo de saída com vazio
                File.WriteAllText(_outputFile, string.Empty);

                // resetar índices e rótulos
                _currentHandIndex = 0;
                lblAddedHands.Text = "Adicionadas: 0";
                // atualizar próxima mão
                UpdateNextHandCardsLabel();

                // limpar janela da mesa se aberta
                if (_tableWindow != null && !_tableWindow.IsDisposed)
                    _tableWindow.SetHands(Enumerable.Empty<string[]>());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível reiniciar o arquivo de saída: " + ex.Message);
            }
        }

    }
}
