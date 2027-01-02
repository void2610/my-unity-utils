using System;
using System.IO;
using UnityEngine;

namespace Void2610.UnityTemplate
{
    /// <summary>
    /// プラットフォーム別のデータ永続化を抽象化するユーティリティ
    /// WebGLとその他のプラットフォームで異なる保存方法を自動的に切り替える
    ///
    /// 使用例:
    /// - ゲームの設定データの保存（音量、画質設定など）
    /// - プレイヤーの進行状況の保存
    /// - ハイスコアやアチーブメントの記録
    /// - WebGLビルド対応のセーブシステム
    ///
    /// プラットフォーム別の動作:
    /// - WebGL: PlayerPrefsを使用（ブラウザのLocalStorage）
    /// - その他: Application.persistentDataPath にJSONファイルとして保存
    ///
    /// 使い方:
    /// // データの保存
    /// string jsonData = JsonUtility.ToJson(gameData);
    /// DataPersistence.SaveData("save_data", jsonData);
    ///
    /// // データの読み込み
    /// string jsonData = DataPersistence.LoadData("save_data");
    /// if (jsonData != null)
    /// {
    ///     gameData = JsonUtility.FromJson<GameData>(jsonData);
    /// }
    ///
    /// // データの存在確認
    /// if (DataPersistence.DataExists("save_data"))
    /// {
    ///     // データが存在する
    /// }
    ///
    /// // データの削除
    /// DataPersistence.DeleteData("save_data");
    /// </summary>
    public static class DataPersistence
    {
        /// <summary>
        /// 非 WebGL 環境の保存先ディレクトリを差し替える。null なら Application.persistentDataPath
        /// テストが本番のセーブデータを読み書きしないよう、一時ディレクトリへ逃がすために使う
        /// </summary>
        public static string RootDirectoryOverride { get; set; }

        /// <summary>
        /// データを保存
        /// </summary>
        /// <param name="key">データのキー（ファイル名またはPlayerPrefsキー）</param>
        /// <param name="data">保存するJSONデータ</param>
        /// <returns>保存が成功したかどうか</returns>
        public static bool SaveData(string key, string data)
        {
            try
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                // WebGL環境ではPlayerPrefsに保存
                PlayerPrefs.SetString(key, data);
                PlayerPrefs.Save();
#else
                // 書いている途中で落ちても前の内容が残るよう、別のファイルに書き終えてから置き換える
                var filePath = GetFilePath(key);
                var temporaryPath = GetTemporaryFilePath(filePath);
                File.WriteAllText(temporaryPath, data);
                if (File.Exists(filePath)) File.Replace(temporaryPath, filePath, null);
                else File.Move(temporaryPath, filePath);
#endif
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"データの保存に失敗しました ({key}): {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// データを読み込み
        /// </summary>
        /// <param name="key">データのキー（ファイル名またはPlayerPrefsキー）</param>
        /// <returns>読み込んだデータ（存在しない場合はnull）</returns>
        public static string LoadData(string key)
        {
            try
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                return PlayerPrefs.GetString(key, null);
#else
                var filePath = GetFilePath(key);
                if (!File.Exists(filePath)) return null;
                return File.ReadAllText(filePath);
#endif
            }
            catch (Exception e)
            {
                Debug.LogError($"データの読み込みに失敗しました ({key}): {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// データが存在するかチェック
        /// </summary>
        /// <param name="key">データのキー</param>
        /// <returns>データの存在有無</returns>
        public static bool DataExists(string key)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return PlayerPrefs.HasKey(key) && !string.IsNullOrEmpty(PlayerPrefs.GetString(key, ""));
#else
            var filePath = GetFilePath(key);
            return File.Exists(filePath);
#endif
        }

        /// <summary>
        /// データを削除
        /// </summary>
        /// <param name="key">データのキー</param>
        /// <returns>削除が成功したかどうか</returns>
        public static bool DeleteData(string key)
        {
            try
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                if (PlayerPrefs.HasKey(key))
                {
                    PlayerPrefs.DeleteKey(key);
                    PlayerPrefs.Save();
                    return true;
                }
                return false;
#else
                var filePath = GetFilePath(key);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                return false;
#endif
            }
            catch (Exception e)
            {
                Debug.LogError($"データの削除に失敗しました ({key}): {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// 指定キーの本体と書きかけの一時ファイルを消す。両方が存在しない場合も成功とし、退避分を消せない場合は本体を残す。
        /// </summary>
        public static bool TryDeleteDataWithTemporary(string key)
        {
            try
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                return !PlayerPrefs.HasKey(key) || DeleteData(key);
#else
                var filePath = GetFilePath(key);
                File.Delete(GetTemporaryFilePath(filePath));
                File.Delete(filePath);
                return true;
#endif
            }
            catch (DirectoryNotFoundException)
            {
                // 保存先自体が無い場合は、削除済みと同じ
                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }

        private static string GetTemporaryFilePath(string filePath) => filePath + ".tmp";

        /// <summary>
        /// ファイルパスを取得（非WebGL環境用）
        /// </summary>
        private static string GetFilePath(string key)
        {
            // キーに拡張子が含まれていない場合は.jsonを追加
            if (!key.EndsWith(".json"))
            {
                key += ".json";
            }
            return Path.Combine(RootDirectoryOverride ?? Application.persistentDataPath, key);
        }
    }
}
