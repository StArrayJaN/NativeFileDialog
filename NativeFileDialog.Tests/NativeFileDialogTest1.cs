namespace NativeFileDialog.Tests;

/// <summary>
/// 打开文件对话框功能的单元测试
/// Unit tests for file dialog functionality
/// </summary>
public class NativeFileDialogTests
{
    /// <summary>
    /// 测试打开文件对话框
    /// Test opening file dialog
    /// </summary>
    [Test]
    public void TestSelectFile()
    {
        IFileDialog dialog = NativeFileDialog.GetFileDialog();
        if (dialog == null)
        {
            Assert.Fail("File dialog not supported on this platform");
        }
        string basePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var selectedFiles = dialog.OpenFile("Select a file to open", basePath, new OpenFileFilter
        {
            Filter = new Dictionary<string, List<string>>
            {
                { "Text Files", ["txt", "log"] },
                { "Markdown Files", ["md"] },
                { "C# Files", ["cs"] }
            },
            IncludeAllFiles = true
        });
        if (selectedFiles != null)
        {
            foreach (var file in selectedFiles)
            {
                Console.WriteLine(file);
            }
        }
    }

    /// <summary>
    /// 测试保存文件对话框
    /// Test saving file dialog
    /// </summary>
    [Test]
    public void TestSaveFile()
    {
        IFileDialog dialog = NativeFileDialog.GetFileDialog();
        if (dialog == null)
        {
            Assert.Fail("File dialog not supported on this platform");
        }
        string basePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var savedPath = dialog.SaveFile("Save file as", basePath, "untitled", new SaveFileFilter
        {
            Filter = new Dictionary<string, string>
            {
                { "Text Files", "txt" },
                { "Markdown Files", "md" },
                { "JSON Files", "json" }
            },
            IncludeAllFiles = false
        });
        Console.WriteLine(savedPath);
    }

    /// <summary>
    /// 测试打开文件夹对话框
    /// Test opening folder dialog
    /// </summary>
    [Test]
    public void TestSelectFolder()
    {
        IFileDialog dialog = NativeFileDialog.GetFileDialog();
        if (dialog == null)
        {
            Assert.Fail("File dialog not supported on this platform");
        }
        string basePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var selectedFolder = dialog.OpenFolder("Select a folder", basePath);
        Console.WriteLine(selectedFolder);
    }
    
    /// <summary>
    /// 测试 OpenFile 是否保持工作目录
    /// Test if OpenFile preserves working directory
    /// </summary>
    [Test]
    public void TestOpenFilePreservesWorkingDirectory()
    {
        IFileDialog dialog = NativeFileDialog.GetFileDialog();
        if (dialog == null)
        {
            Assert.Fail("File dialog not supported on this platform");
        }

        string originalDir = Directory.GetCurrentDirectory();
        string basePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        try
        {
            // 调用 OpenFile（用户会取消对话框）
            // Call OpenFile (user will cancel dialog)
            var selectedFiles = dialog.OpenFile("Select a file to open", basePath, new OpenFileFilter
            {
                Filter = new Dictionary<string, List<string>>
                {
                    { "Text Files", ["txt", "log"] },
                    { "Markdown Files", ["md"] },
                    { "C# Files", ["cs"] }
                },
                IncludeAllFiles = true
            });

            string currentDir = Directory.GetCurrentDirectory();
            Assert.That(currentDir, Is.EqualTo(originalDir),
                $"Working directory changed after OpenFile. Original: {originalDir}, Current: {currentDir}");
            Console.WriteLine($"✓ Working directory preserved after OpenFile: {currentDir}");
        }
        finally
        {
            Directory.SetCurrentDirectory(originalDir);
        }
    }

    /// <summary>
    /// 测试 SaveFile 是否保持工作目录
    /// Test if SaveFile preserves working directory
    /// </summary>
    [Test]
    public void TestSaveFilePreservesWorkingDirectory()
    {
        IFileDialog dialog = NativeFileDialog.GetFileDialog();
        if (dialog == null)
        {
            Assert.Fail("File dialog not supported on this platform");
        }

        string originalDir = Directory.GetCurrentDirectory();
        string basePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        try
        {
            // 调用 SaveFile（用户会取消对话框）
            var savedPath = dialog.SaveFile("Save file as", basePath, "untitled", new SaveFileFilter
            {
                Filter = new Dictionary<string, string>
                {
                    { "Text Files", "txt" },
                    { "Markdown Files", "md" },
                    { "JSON Files", "json" }
                },
                IncludeAllFiles = false
            });

            string currentDir = Directory.GetCurrentDirectory();
            Assert.That(currentDir, Is.EqualTo(originalDir),
                $"Working directory changed after SaveFile. Original: {originalDir}, Current: {currentDir}");
            Console.WriteLine($"✓ Working directory preserved after SaveFile: {currentDir}");
        }
        finally
        {
            Directory.SetCurrentDirectory(originalDir);
        }
    }

    /// <summary>
    /// 测试 OpenFolder 是否保持工作目录
    /// Test if OpenFolder preserves working directory
    /// </summary>
    [Test]
    public void TestOpenFolderPreservesWorkingDirectory()
    {
        IFileDialog dialog = NativeFileDialog.GetFileDialog();
        if (dialog == null)
        {
            Assert.Fail("File dialog not supported on this platform");
        }

        string originalDir = Directory.GetCurrentDirectory();
        string basePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        try
        {
            // 调用 OpenFolder（用户会取消对话框）
            var selectedFolder = dialog.OpenFolder("Select a folder", basePath);

            string currentDir = Directory.GetCurrentDirectory();
            Assert.That(currentDir, Is.EqualTo(originalDir),
                $"Working directory changed after OpenFolder. Original: {originalDir}, Current: {currentDir}");
            Console.WriteLine($"✓ Working directory preserved after OpenFolder: {currentDir}");
        }
        finally
        {
            Directory.SetCurrentDirectory(originalDir);
        }
    }

    /// <summary>
    /// 测试多选文件功能
    /// Test multi-select file functionality
    /// </summary>
    [Test]
    public void TestMultiSelectFiles()
    {
        IFileDialog dialog = NativeFileDialog.GetFileDialog();
        if (dialog == null)
        {
            Assert.Fail("File dialog not supported on this platform");
        }

        string basePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var selectedFiles = dialog.OpenFile("Select multiple files", basePath, new OpenFileFilter
        {
            Filter = new Dictionary<string, List<string>>
            {
                { "Text Files", ["txt", "log"] },
                { "Markdown Files", ["md"] },
                { "C# Files", ["cs"] }
            },
            IncludeAllFiles = true
        }, multiSelect: true);

        if (selectedFiles != null && selectedFiles.Length > 0)
        {
            Console.WriteLine($"Selected {selectedFiles.Length} file(s):");
            foreach (var file in selectedFiles)
            {
                Console.WriteLine($"  - {file}");
                Assert.That(File.Exists(file), Is.True, $"Selected file does not exist: {file}");
            }
        }
        else
        {
            Console.WriteLine("No files selected or user cancelled");
        }
    }

    /// <summary>
    /// 测试单选模式返回数组
    /// Test single-select mode returns array
    /// </summary>
    [Test]
    public void TestSingleSelectReturnsArray()
    {
        IFileDialog dialog = NativeFileDialog.GetFileDialog();
        if (dialog == null)
        {
            Assert.Fail("File dialog not supported on this platform");
        }

        string basePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var selectedFiles = dialog.OpenFile("Select a single file", basePath, new OpenFileFilter
        {
            Filter = new Dictionary<string, List<string>>
            {
                { "All Files", ["*"] }
            },
            IncludeAllFiles = true
        }, multiSelect: false);

        if (selectedFiles != null)
        {
            Assert.That(selectedFiles, Is.InstanceOf<string[]>(), "Return value should be string array");
            Assert.That(selectedFiles.Length, Is.GreaterThan(0), "Array should contain at least one element");
            
            if (selectedFiles.Length == 1)
            {
                Console.WriteLine($"✓ Single file selected: {selectedFiles[0]}");
                Assert.That(File.Exists(selectedFiles[0]), Is.True, "Selected file should exist");
            }
            else
            {
                Assert.Fail($"Single-select mode returned {selectedFiles.Length} files instead of 1");
            }
        }
        else
        {
            Console.WriteLine("User cancelled the dialog");
        }
    }

    /// <summary>
    /// 测试多选模式保持工作目录
    /// Test if multi-select preserves working directory
    /// </summary>
    [Test]
    public void TestMultiSelectPreservesWorkingDirectory()
    {
        IFileDialog dialog = NativeFileDialog.GetFileDialog();
        if (dialog == null)
        {
            Assert.Fail("File dialog not supported on this platform");
        }

        string originalDir = Directory.GetCurrentDirectory();
        string basePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        try
        {
            // 调用 OpenFile 多选模式（用户会取消对话框）
            // Call OpenFile in multi-select mode (user will cancel dialog)
            var selectedFiles = dialog.OpenFile("Select multiple files", basePath, new OpenFileFilter
            {
                Filter = new Dictionary<string, List<string>>
                {
                    { "All Files", ["*"] }
                },
                IncludeAllFiles = true
            }, multiSelect: true);

            string currentDir = Directory.GetCurrentDirectory();
            Assert.That(currentDir, Is.EqualTo(originalDir),
                $"Working directory changed after multi-select OpenFile. Original: {originalDir}, Current: {currentDir}");
            Console.WriteLine($"✓ Working directory preserved after multi-select: {currentDir}");
        }
        finally
        {
            Directory.SetCurrentDirectory(originalDir);
        }
    }
}