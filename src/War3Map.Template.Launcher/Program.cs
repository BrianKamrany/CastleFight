using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

using War3Net.Build;
using War3Net.Build.Extensions;
using War3Net.Build.Import;
using War3Net.Build.Providers;
using War3Net.Build.Common;
using War3Net.Build.Info;
using War3Net.Build.Environment;
using War3Net.Build.Object;
using War3Net.Build.Script;

//CustomBuild
using CSharpLua;
using War3Net.IO.Mpq;

namespace War3Map.Template.Launcher
{
    internal static class Program
    {
        // Input
        private const string SourceCodeProjectFolderPath = @"..\..\..\..\War3Map.Template.Source";
        private const string AssetsFolderPath = @"P:\Data\Repositories\CastleFight\Assets";//@".\Assets\";
        private const string BaseMapPath = @"P:\Data\Repositories\CastleFight\BaseMap.w3x";

        // Output
        private const string OutputFolderPath = @"P:\Data\Repositories\CastleFight\versions";
        private const string OutputMapName = Info.MapName + "_" + Info.MapVersion+".w3x";

        // Warcraft III
        private const string Warcraft3ExecutableFilePath = @"C:\Program Files (x86)\Warcraft III\Frozen Throne.exe";
        private const bool isReforged = false;
        private const string GraphicsApi = "Direct3D9";
        private const bool PauseGameOnLoseFocus = false;

        private const bool launch = false;

        private static void Main()
        {
            var mapPath = Path.Combine(OutputFolderPath, OutputMapName);
            var absoluteMapPath = new FileInfo(mapPath).FullName;
            Build(absoluteMapPath);
            Copy(absoluteMapPath);
        }

        private static void Build(string absoluteMapPath)
        {
            Map map = Map.Open(BaseMapPath);
            map.Info = Info.GetMapInfo();

            var scriptBuilder = new MapScriptBuilder();
            var csc = "-define:DEBUG";
            var csproj = Directory.EnumerateFiles(SourceCodeProjectFolderPath, "*.csproj", SearchOption.TopDirectoryOnly).Single();
            var compiler = new Compiler(csproj, OutputFolderPath, string.Empty, null, csc, false, null, string.Empty);
            map.CompileScript(compiler, CSharpLua.CoreSystem.CoreSystemProvider.GetCoreSystemFiles());
            
            var mapBuilder = new MapBuilder(map);
            mapBuilder.AddFiles(AssetsFolderPath, "*", SearchOption.AllDirectories);
            mapBuilder.Build(absoluteMapPath);
        }

        private static void Copy(string absoluteMapPath)
        {
            string absoluteMapPathDest = @"C:\Users\Brian\Documents\Warcraft III\Maps\Download\(12222\" + OutputMapName;
            File.Copy(absoluteMapPath, absoluteMapPathDest, true);
        }

    }
}