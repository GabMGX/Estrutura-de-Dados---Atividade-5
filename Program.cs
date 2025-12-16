static void DirFolder(string path, int level)
{
    try
    {
        string ident = new string('-', level * 2);

        string[] files = Directory.GetFiles(path);

        foreach (string file in files)
        {
            Console.WriteLine($"{ident} {Path.GetFileName(file)}");
        }

        string[] subfolders = Directory.GetDirectories(path);

        foreach (string subfolder in subfolders)
        {
            Console.WriteLine($"{ident} {subfolder}");
            DirFolder(subfolder, level + 1);
        }
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
    }
}


string caminhoInicial = "C:\\Windows\\Web";
DirFolder(caminhoInicial, 0);