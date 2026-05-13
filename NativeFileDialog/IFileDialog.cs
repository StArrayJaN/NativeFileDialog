using System.Runtime.InteropServices;

namespace NativeFileDialog;

/// <summary>
/// 文件对话框接口，提供跨平台的文件选择功能
/// File Dialog Interface providing cross-platform file selection functionality
/// </summary>
public interface IFileDialog
{
    /// <summary>
    /// 打开文件选择对话框
    /// Open file selection dialog
    /// </summary>
    /// <param name="title">对话框标题 | Dialog title</param>
    /// <param name="basePath">初始目录路径 | Initial directory path</param>
    /// <param name="filter">文件过滤器 | File filter</param>
    /// <param name="multiSelect">是否允许多选，默认为false | Whether to allow multiple selection, default is false</param>
    /// <returns>选中的文件路径数组，如果取消则返回 null | Array of selected file paths, returns null if cancelled</returns>
    string[]? OpenFile(string title, string basePath, OpenFileFilter filter, bool multiSelect = false);
    
    /// <summary>
    /// 打开保存文件对话框
    /// Open save file dialog
    /// </summary>
    /// <param name="title">对话框标题 | Dialog title</param>
    /// <param name="basePath">初始目录路径 | Initial directory path</param>
    /// <param name="defaultName">默认文件名 | Default file name</param>
    /// <param name="filter">文件过滤器 | File filter</param>
    /// <returns>保存的文件路径，如果取消则返回 null | Saved file path, returns null if cancelled</returns>
    string? SaveFile(string title, string basePath, string defaultName, SaveFileFilter filter);
    
    /// <summary>
    /// 打开文件夹选择对话框
    /// Open folder selection dialog
    /// </summary>
    /// <param name="title">对话框标题 | Dialog title</param>
    /// <param name="basePath">初始目录路径 | Initial directory path</param>
    /// <returns>选中的文件夹路径，如果取消则返回 null | Selected folder path, returns null if cancelled</returns>
    string? OpenFolder(string title, string basePath);
}

/// <summary>
/// 文件对话框工厂类，根据操作系统返回对应的实现
/// File Dialog Factory Class returning corresponding implementation based on operating system
/// </summary>
public static class NativeFileDialog
{
    /// <summary>
    /// 获取当前平台的文件对话框实例
    /// Get file dialog instance for current platform
    /// </summary>
    /// <returns>文件对话框实例，如果平台不支持则返回 null | File dialog instance, returns null if platform not supported</returns>
    public static IFileDialog? GetFileDialog()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return new WindowsFileDialog();
        }
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return new LinuxFileDialog();
        }
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return new MacOSFileDialog();
        }
        return null;
    }
}