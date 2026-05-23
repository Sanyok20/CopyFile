namespace CopyFile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("------- File Copy Program --------");

                Console.Write("From (file path) : ");
                string sourcePath = Console.ReadLine()!;

                Console.Write("To (folder path) : ");
                string destinationFolder = Console.ReadLine()!;

                if (!File.Exists(sourcePath))
                {
                    Console.WriteLine("Source file not found");
                    return;
                }

                if (!Directory.Exists(destinationFolder))
                {
                    Console.WriteLine("Folder not found");
                    return;
                }

                string fileName = Path.GetFileName(sourcePath);

                string destinationPath = Path.Combine(destinationFolder, fileName);

                File.Copy(sourcePath, destinationPath, true);

                Console.WriteLine("File copied successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error : {ex.Message}");
            }
        }
    }
}