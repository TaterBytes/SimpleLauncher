// SimpleLauncher - Child-safe desktop launcher for Windows
// Copyright (C) 2024-2026 TaterBytes (YKno)
// Licensed under GNU GPLv3

using System;
using System.Reflection;
using System.Security.Cryptography;
using System.Windows.Forms;
using SimpleLauncher;
using SimpleLauncher.Forms1;

internal static class Program
{
    private const string ExpectedIconHash = "83C3918FD67E57CB211DF4BAB763D27434A357D6E5F2F2FEC2D6B166D81F7831";

    [STAThread]
    static void Main()
    {
        if (!VerifyIntegrity())
            Environment.Exit(0);

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        var settings = LauncherSettings.Load();
        Application.Run(new Form1(settings));
    }

    private static bool VerifyIntegrity()
    {
        try
        {
            var asm = Assembly.GetExecutingAssembly();
            var name = asm.GetName().Name;
            var product = asm.GetCustomAttribute<AssemblyProductAttribute>()?.Product;
            var company = asm.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company;

            if (name != "SimpleLauncher" || product != "SimpleLauncher" || company != "TaterBytes")
                return false;

            using var stream = asm.GetManifestResourceStream("SimpleLauncher.Assets.SimpleLauncher.ico");
            if (stream == null)
                return false;

            using var sha = SHA256.Create();
            var hash = Convert.ToHexString(sha.ComputeHash(stream));

            return string.Equals(hash, ExpectedIconHash, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }
}