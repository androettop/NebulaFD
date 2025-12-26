using System;
using Nebula;
using Nebula.Core.Data.Chunks.BankChunks.Images;
using Nebula.Core.Utilities;
using Nebula.Tools.GameDumper;
using Spectre.Console;
using System.Drawing;
using Image = Nebula.Core.Data.Chunks.BankChunks.Images.Image;

namespace GameDumper.AssetDumpers
{
    public class ImageDumper
    {
        public static void Execute()
        {
            ProgressTask? task = AssetDump.ProgressContext!.AddTask($"[{NebulaCore.ColorRules[4]}]Dumping Images[/]");
            string path = "Dumps\\" + Utilities.ClearName(NebulaCore.PackageData.AppName) + "\\Images\\";
            task.MaxValue = NebulaCore.PackageData.ImageBank.Images.Count;
            Directory.CreateDirectory(path);

            Image[] images = NebulaCore.PackageData.ImageBank.Images.Values.ToArray();
            List<Task> imgTasks = new List<Task>();
            if (Parameters.GPUAcceleration)
                ImageTranslatorGPU.GetAccelerator();
            foreach (Image image in images)
            {
                Task imgTask = Task.Factory.StartNew(() =>
                {
                    try
                    {
                        Bitmap bmp = image.GetBitmap();
                        bmp.Save(path + image.Handle + ".png");
                        image.DisposeBmp();
                    }
                    catch (Exception ex)
                    {
                        // Log with details to diagnose corrupt image data without stopping the whole dump.
                        Logger.LogType(typeof(ImageDumper), $"Image {image.Handle} failed gm={image.GraphicMode} size={image.Width}x{image.Height} flags={image.Flags.Value} imageData={image.ImageData.Length}: {ex}", NebulaCore.ColorRules[0]);
                        AnsiConsole.MarkupLine($"[red]Image {image.Handle} failed: {ex.Message}[/]");
                    }
                    finally
                    {
                        task.Increment(1);
                    }
                });
                imgTasks.Add(imgTask);
            }
            Task.WaitAll(imgTasks.ToArray());
            task.StopTask();
        }
    }
}
