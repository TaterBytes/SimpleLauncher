using System.Runtime.InteropServices;
using System.Text;

public class IniFile
{
    private readonly string path;

    public IniFile(string iniPath)
    {
        path = iniPath;
    }

    [DllImport("kernel32", CharSet = CharSet.Unicode)]
    private static extern long WritePrivateProfileString(string section, string key, string value, string filePath);

    [DllImport("kernel32", CharSet = CharSet.Unicode)]
    private static extern int GetPrivateProfileString(
        string section,
        string key,
        string defaultValue,
        StringBuilder retVal,
        int size,
        string filePath);

    public void Write(string section, string key, string value)
    {
        WritePrivateProfileString(section, key, value, path);
    }

    public string Read(string section, string key, string defaultValue = "")
    {
        var retVal = new StringBuilder(255);
        GetPrivateProfileString(section, key, defaultValue, retVal, retVal.Capacity, path);
        return retVal.ToString();
    }
}
