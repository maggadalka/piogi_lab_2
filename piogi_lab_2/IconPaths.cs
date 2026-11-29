using System;
using System.IO;

namespace piogi_lab_2
{
    // Иконки противников — только Icons/Monsters
    public static class IconPaths
    {
        public static string FindDefaultIconsFolder()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            string[] candidates =
            {
                Path.Combine(baseDir, "Icons", "Monsters"),
                // bin\Debug → папка проекта
                Path.GetFullPath(Path.Combine(baseDir, @"..\..\Icons\Monsters")),
                Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\Icons\Monsters")),
            };

            foreach (string path in candidates)
            {
                if (Directory.Exists(path))
                    return path;
            }

            return Path.Combine(baseDir, "Icons", "Monsters");
        }

        // Ищем png по имени файла в папке Monsters
        public static string ResolveIconFile(string iconsFolder, string iconName)
        {
            if (string.IsNullOrWhiteSpace(iconsFolder) || string.IsNullOrWhiteSpace(iconName))
                return null;

            string direct = Path.Combine(iconsFolder, iconName);
            if (File.Exists(direct))
                return direct;

            string fileName = Path.GetFileName(iconName);
            try
            {
                foreach (string file in Directory.GetFiles(iconsFolder, fileName, SearchOption.AllDirectories))
                    return file;
            }
            catch
            {
                // нет доступа к папке
            }

            return null;
        }

        public static string[] GetAllPngFiles(string iconsFolder)
        {
            if (!Directory.Exists(iconsFolder))
                return new string[0];

            return Directory.GetFiles(iconsFolder, "*.png", SearchOption.TopDirectoryOnly);
        }
    }
}
