using System.Text;

namespace WebApplication1
{
    public static class FileService
    {
        public static string GetData(string folderPath)
        {
            StringBuilder result = new StringBuilder();
            var files = Directory.GetFiles(folderPath, "*", SearchOption.AllDirectories);
            foreach (var file in files)
            {
                if (File.Exists(file))
                {
                    string relativePath = Path.GetRelativePath(folderPath, file);
                    result.AppendLine(relativePath);
                }

            }

            return result.ToString();
        }
    }
}
