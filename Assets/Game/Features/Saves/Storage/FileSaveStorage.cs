using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using Features.Saves.Configs;

namespace Features.Saves.Storage
{
    public class FileSaveStorage : ISaveStorage
    {
        private readonly SaveConfig _config;
        private readonly string _directory;

        public FileSaveStorage(SaveConfig config, string directory)
        {
            _config = config;
            _directory = directory;
        }

        public UniTask<IReadOnlyList<string>> Load()
        {
            var result = new List<string>();
            var mainPath = GetPath(_config.MainFileName);
            var backupPath = GetPath(_config.BackupFileName);

            if (File.Exists(mainPath) == true)
            {
                result.Add(File.ReadAllText(mainPath));
            }

            if (File.Exists(backupPath) == true)
            {
                result.Add(File.ReadAllText(backupPath));
            }

            return UniTask.FromResult<IReadOnlyList<string>>(result);
        }

        public UniTask Save(string json)
        {
            Directory.CreateDirectory(_directory);

            var mainPath = GetPath(_config.MainFileName);
            var backupPath = GetPath(_config.BackupFileName);
            var temporaryPath = GetPath(_config.TemporaryFileName);

            File.WriteAllText(temporaryPath, json);

            if (File.Exists(mainPath) == true)
            {
                if (File.Exists(backupPath) == true)
                {
                    File.Delete(backupPath);
                }

                File.Move(mainPath, backupPath);
            }

            File.Move(temporaryPath, mainPath);

#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLFileSync.Persist();
#endif

            return UniTask.CompletedTask;
        }

        public UniTask Delete()
        {
            DeleteIfExists(GetPath(_config.MainFileName));
            DeleteIfExists(GetPath(_config.BackupFileName));
            DeleteIfExists(GetPath(_config.TemporaryFileName));

#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLFileSync.Persist();
#endif

            return UniTask.CompletedTask;
        }

        private string GetPath(string fileName)
        {
            return Path.Combine(_directory, fileName);
        }

        private void DeleteIfExists(string path)
        {
            if (File.Exists(path) == true)
            {
                File.Delete(path);
            }
        }
    }
}
