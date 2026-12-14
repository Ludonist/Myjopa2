using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CS2MapCompiler
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string cs2dir;
        string resourcecompiler;
        string addonname;
        string mapname;
        string mappath;
        string outputpath;
        Process process;
        bool compiling;
        bool cancelRequested;
        string logFile;
        int stage; // 0 = single command, 1 = geometry stage, 2 = lighting stage

        #region Startup and validation

        private string GetCS2Dir()
        {
            string steamPath = (string)Registry.GetValue("HKEY_CURRENT_USER\\Software\\Valve\\Steam", "SteamPath", "");
            if (string.IsNullOrEmpty(steamPath))
                return null;

            string pathsFile = Path.Combine(steamPath, "steamapps", "libraryfolders.vdf");
            if (!File.Exists(pathsFile))
                return null;

            List<string> libraries = new List<string>();
            libraries.Add(steamPath);

            // libraryfolders.vdf lines look like:  "path"    "C:\\Program Files (x86)\\Steam"
            Regex pathRegex = new Regex("\"([A-Za-z]:[^\"]*)\"");
            foreach (var line in File.ReadAllLines(pathsFile))
            {
                foreach (Match m in pathRegex.Matches(line))
                {
                    // vdf escapes backslashes: \\ becomes a single \
                    string lib = m.Groups[1].Value.Replace("\\\\", "\\");
                    if (Directory.Exists(lib) && !libraries.Contains(lib))
                        libraries.Add(lib);
                }
            }

            foreach (var library in libraries)
            {
                string cs2Path = Path.Combine(library, "steamapps\\common\\Counter-Strike Global Offensive\\game\\bin\\win64");
                if (Directory.Exists(cs2Path))
                    return cs2Path;
            }
            return null;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lightmapres.SelectedIndex = 2;      // 2048
            lightmapquality.SelectedIndex = 1;  // Standard
            threadsUpDown.Value = Math.Max(1, Math.Min(64, Environment.ProcessorCount));
            cs2dir = GetCS2Dir();
            CS2Validator();
        }

        void CS2Validator()
        {
            if (!string.IsNullOrEmpty(cs2dir) && File.Exists(Path.Combine(cs2dir, "cs2.exe")))
            {
                cs2status.Text = "Found";
                cs2status.ForeColor = Color.Green;
                if (File.Exists(Path.Combine(cs2dir, "resourcecompiler.exe")))
                {
                    resourcecompiler = Path.Combine(cs2dir, "resourcecompiler.exe");
                    wststatus.Text = "Found";
                    wststatus.ForeColor = Color.Green;
                    button1.Enabled = true;
                }
                else
                {
                    wststatus.Text = "Not Found";
                    wststatus.ForeColor = Color.DarkRed;
                    MessageBox.Show("Please install the CS2 Workshop Tools (resourcecompiler.exe is missing)!", "CS2 Map Compiler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    button1.Enabled = false;
                }
            }
            else
            {
                cs2status.Text = "Not Found";
                cs2status.ForeColor = Color.DarkRed;
                wststatus.Text = "Not Found";
                wststatus.ForeColor = Color.DarkRed;
                MessageBox.Show("CS2 installation not found! Set the path manually with Custom Path.", "CS2 Map Compiler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = false;
            }
        }

        #endregion

        #region Command building

        List<string> GeometryFlags()
        {
            var args = new List<string>();
            if (buildworld.Checked) args.Add("-world");
            if (!settlephys.Checked) args.Add("-nosettle");
            if (buildPhys.Checked) args.Add("-phys");
            if (buildVis.Checked) args.Add("-vis");
            if (buildNav.Checked) args.Add("-nav");
            return args;
        }

        List<string> LightingFlags()
        {
            var args = new List<string>();
            if (rbLightNone.Checked)
            {
                args.Add("-nolightmaps");
                return args;
            }
            args.Add("-bakelighting");
            if (rbLightCPULegacy.Checked)
                args.Add("-lightmapcpu"); // removed by Valve around January 2025, only works on old builds
            args.Add("-lightmapMaxResolution " + lightmapres.Text);
            args.Add("-lightmapDoWeld");
            args.Add("-lightmapVRadQuality " + lightmapquality.SelectedIndex.ToString());
            if (!compression.Checked)
                args.Add("-lightmapDisableFiltering");
            args.Add("-lightmapLocalCompile");
            return args;
        }

        string BaseArgs(int threads)
        {
            return string.Format("-threads {0} -fshallow -maxtextureres 256 -dxlevel 110 -quiet -unbufferedio -i \"{1}\" -noassert ",
                threads, mappath);
        }

        string Tail()
        {
            return " -retail -breakpad -nop4 -outroot \"" + outputpath + "\"";
        }

        string CommandGeometry()
        {
            return BaseArgs((int)threadsUpDown.Value) + string.Join(" ", GeometryFlags()) + Tail();
        }

        string CommandLighting()
        {
            return BaseArgs((int)threadsUpDown.Value) + string.Join(" ", LightingFlags()) + Tail();
        }

        string CommandFull()
        {
            var flags = new List<string>(GeometryFlags());
            flags.AddRange(LightingFlags());
            return BaseArgs((int)threadsUpDown.Value) + string.Join(" ", flags) + Tail();
        }

        #endregion

        #region Compile pipeline

        private void button1_Click(object sender, EventArgs e)
        {
            if (compiling) return;
            if (string.IsNullOrEmpty(mappath) || string.IsNullOrEmpty(outputpath) || string.IsNullOrEmpty(resourcecompiler))
            {
                MessageBox.Show("Open a .vmap first and make sure CS2 + Workshop Tools were found.", "CS2 Map Compiler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (File.Exists(Path.Combine(outputpath, Path.GetFileNameWithoutExtension(mapname) + ".vpk")))
            {
                if (MessageBox.Show("Overwrite the existing map .vpk?", "CS2 Map Compiler", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
            }
            logFile = Path.Combine(outputpath, "compile_log_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt");
            txtLog.Clear();
            cancelRequested = false;
            compiling = true;
            SetUIBusy(true);
            Task.Run(() => RunPipeline());
        }

        void RunPipeline()
        {
            try
            {
                if (chkStaged.Checked && !rbLightNone.Checked)
                {
                    stage = 1;
                    LogLine("=== Stage 1/2: world / physics / vis / nav (CPU) ===");
                    RunCompiler(CommandGeometry());

                    stage = 2;
                    string mode = rbLightCPULegacy.Checked ? "CPU legacy, -lightmapcpu" : "GPU, VRAD2, needs RTX 20xx+ / RX 6xxx+";
                    LogLine("=== Stage 2/2: lighting bake (" + mode + ") ===");
                    RunCompiler(CommandLighting());
                }
                else
                {
                    stage = 0;
                    LogLine("=== Single-command compile ===");
                    RunCompiler(CommandFull());
                }
                LogLine("");
                LogLine("DONE: " + DateTime.Now);
                LogLine("Map package: " + Path.Combine(outputpath, Path.GetFileNameWithoutExtension(mapname) + ".vpk"));
            }
            catch (OperationCanceledException)
            {
                LogLine("CANCELLED by user.");
            }
            catch (Exception ex)
            {
                LogLine("ERROR: " + ex.Message);
            }
            finally
            {
                compiling = false;
                try { BeginInvoke((Action)(() => SetUIBusy(false))); } catch { }
            }
        }

        void RunCompiler(string args)
        {
            process = new Process();
            process.StartInfo.FileName = resourcecompiler;
            process.StartInfo.Arguments = args;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.CreateNoWindow = true;
            process.OutputDataReceived += (s, ev) => { if (ev.Data != null) LogLine(ev.Data); };
            process.ErrorDataReceived += (s, ev) => { if (ev.Data != null) LogLine(ev.Data); };

            LogLine("> " + resourcecompiler);
            LogLine("> " + args);
            LogLine("");

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            process.WaitForExit();

            if (cancelRequested)
                throw new OperationCanceledException();
            if (process.ExitCode != 0)
                throw new Exception("resourcecompiler exited with code " + process.ExitCode + ". " + LightingHint());
        }

        string LightingHint()
        {
            if (stage == 2 && rbLightGPU.Checked)
                return "If the messages above mention ray tracing / DXR: this GPU cannot bake lightmaps (GTX 10xx and older have no RT cores). Bake on any RTX-capable machine instead (e.g. a rented vast.ai RTX 3090, roughly 0.1-0.3 USD per hour) using Export .bat.";
            if (stage == 2 && rbLightCPULegacy.Checked)
                return "CPU lightmaps (-lightmapcpu) were removed by Valve in early 2025 and only work on old CS2 builds; use GPU mode on an RTX-capable machine instead.";
            return "";
        }

        void LogLine(string s)
        {
            string line = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + s;
            if (txtLog != null && txtLog.IsHandleCreated)
            {
                try
                {
                    if (InvokeRequired)
                        BeginInvoke((Action)(() => AppendLog(line)));
                    else
                        AppendLog(line);
                }
                catch { }
            }
        }

        void AppendLog(string line)
        {
            txtLog.AppendText(line + Environment.NewLine);
            if (!string.IsNullOrEmpty(logFile))
            {
                try { File.AppendAllText(logFile, line + Environment.NewLine); } catch { }
            }
        }

        void SetUIBusy(bool busy)
        {
            button1.Enabled = !busy;
            button2.Enabled = busy;
            button7.Enabled = !busy;
            button4.Enabled = !busy;
            button5.Enabled = !busy;
            button3.Enabled = !busy;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (process == null) return;
            try
            {
                if (!process.HasExited)
                {
                    cancelRequested = true;
                    process.Kill();
                }
            }
            catch { }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog file = new OpenFileDialog();
            file.Filter = "cs2.exe |*.exe";
            if (file.ShowDialog() == DialogResult.OK)
            {
                cs2dir = Path.GetDirectoryName(file.FileName);
                CS2Validator();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog file = new OpenFileDialog();
            if (!string.IsNullOrEmpty(cs2dir) && Directory.Exists(cs2dir))
            {
                try
                {
                    DirectoryInfo di = new DirectoryInfo(cs2dir); // ...\game\bin\win64
                    if (di.Parent != null && di.Parent.Parent != null && di.Parent.Parent.Parent != null)
                        file.InitialDirectory = Path.Combine(di.Parent.Parent.Parent.FullName, "content", "csgo_addons");
                }
                catch { }
            }
            file.Filter = "Hammer Map File |*.vmap";
            if (file.ShowDialog() == DialogResult.OK)
            {
                mappath = file.FileName;
                mapname = Path.GetFileName(file.FileName);
                addonname = new DirectoryInfo(Path.GetDirectoryName(file.FileName)).Name;
                if (!string.IsNullOrEmpty(cs2dir))
                    outputpath = Path.GetDirectoryName(Path.GetDirectoryName(cs2dir)); // ...\game
                outputdir.Text = outputpath;
                button5.Enabled = true;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SaveFileDialog file = new SaveFileDialog();
            file.FileName = "Select Here";
            file.Filter = "Directory | directory";
            if (file.ShowDialog() == DialogResult.OK)
            {
                outputpath = Path.GetDirectoryName(file.FileName);
                outputdir.Text = outputpath;
            }
        }

        #endregion

        #region Export .bat

        private void button7_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(mappath) || string.IsNullOrEmpty(outputpath) || string.IsNullOrEmpty(resourcecompiler))
            {
                MessageBox.Show("Open a .vmap first.", "CS2 Map Compiler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Batch file|*.bat";
            sfd.FileName = "compile_" + Path.GetFileNameWithoutExtension(mapname) + ".bat";
            if (sfd.ShowDialog() != DialogResult.OK) return;
            File.WriteAllText(sfd.FileName, BuildBat(), Encoding.ASCII);
            MessageBox.Show("Saved: " + sfd.FileName + Environment.NewLine +
                "Run it on any Windows machine with CS2 + Workshop Tools (e.g. a rented RTX box) to compile and bake this exact map.",
                "CS2 Map Compiler", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        string BuildBat()
        {
            var sb = new StringBuilder();
            sb.AppendLine("@echo off");
            sb.AppendLine("REM Generated by CS2MapCompiler (improved fork) on " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            sb.AppendLine();
            sb.AppendLine("set \"RC=" + resourcecompiler + "\"");
            sb.AppendLine("set \"MAP=" + mappath + "\"");
            sb.AppendLine("set \"OUT=" + outputpath + "\"");
            sb.AppendLine("set \"THREADS=" + (int)threadsUpDown.Value + "\"");
            sb.AppendLine();
            if (chkStaged.Checked && !rbLightNone.Checked)
            {
                sb.AppendLine("echo ======== Stage 1/2: world / physics / vis / nav (CPU) ========");
                sb.AppendLine("\"%RC%\" -threads %THREADS% -fshallow -maxtextureres 256 -dxlevel 110 -quiet -unbufferedio -i \"%MAP%\" -noassert " + Join(GeometryFlags()) + " -retail -breakpad -nop4 -outroot \"%OUT%\"");
                sb.AppendLine("if errorlevel 1 goto :err");
                sb.AppendLine();
                sb.AppendLine("echo ======== Stage 2/2: lighting bake ========");
                sb.AppendLine("\"%RC%\" -threads %THREADS% -fshallow -maxtextureres 256 -dxlevel 110 -quiet -unbufferedio -i \"%MAP%\" -noassert " + Join(LightingFlags()) + " -retail -breakpad -nop4 -outroot \"%OUT%\"");
                sb.AppendLine("if errorlevel 1 goto :err");
            }
            else
            {
                sb.AppendLine("echo ======== Compile (single command) ========");
                var flags = new List<string>(GeometryFlags());
                flags.AddRange(LightingFlags());
                sb.AppendLine("\"%RC%\" -threads %THREADS% -fshallow -maxtextureres 256 -dxlevel 110 -quiet -unbufferedio -i \"%MAP%\" -noassert " + Join(flags) + " -retail -breakpad -nop4 -outroot \"%OUT%\"");
                sb.AppendLine("if errorlevel 1 goto :err");
            }
            sb.AppendLine();
            sb.AppendLine("echo.");
            sb.AppendLine("echo ======== DONE ========");
            sb.AppendLine("pause");
            sb.AppendLine("exit /b 0");
            sb.AppendLine(":err");
            sb.AppendLine("echo.");
            sb.AppendLine("echo Compile FAILED - read the messages above.");
            sb.AppendLine("echo If this was the lighting stage and it failed with a ray-tracing/DXR error,");
            sb.AppendLine("echo this GPU cannot bake lightmaps - run this stage on any RTX 20xx+/RX 6xxx+ machine.");
            sb.AppendLine("pause");
            return sb.ToString();
        }

        string Join(List<string> list)
        {
            return string.Join(" ", list.ToArray());
        }

        #endregion

        private void radioLighting_CheckedChanged(object sender, EventArgs e)
        {
            bool bake = !rbLightNone.Checked;
            lightmapres.Enabled = bake;
            lightmapquality.Enabled = bake;
            compression.Enabled = bake;
        }
    }
}
