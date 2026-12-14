using System.Text;
using System.Text.Json;

namespace ZaruPass.Core.Configuration;

public class Configurator
{
    private string _folder = "";
    private string _secretKey = "";
    private const string _configName = "config.json";
    public Config Config { get; private set; } = new Config();
    private Action<string, byte[]> _saveSecretKey = File.WriteAllBytes;
    private Func<string, byte[]> _readSecretKey = File.ReadAllBytes;
    private string _secretKeyPath = "";
    public Configurator Build()
    {
        _secretKeyPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ZaruPass", "File");
        if (HasConfig())
        {
            var configText = File.ReadAllText(Path.Combine(_folder, _configName));
            var configJson = JsonSerializer.Deserialize<ConfigJson>(configText) ?? new ConfigJson();

            Config.PathDataBase = Crypt.Encoder.Decode(configJson.PathDataBaseBytes, configJson.ConfigSecretKey);
            Config.ConfigSecretKey = configJson.ConfigSecretKey;

            if (configJson.PincodeBytes != null)
            {
                Config.Pincode = Crypt.Encoder.Decode(configJson.PincodeBytes, configJson.ConfigSecretKey);
            }
        }
        else if(!string.IsNullOrEmpty(_secretKey) && !string.IsNullOrEmpty(Config.ConfigSecretKey) && !string.IsNullOrEmpty(Config.PathDataBase))
        {
            SaveConfig();
            SaveSecrectKey();
        }
        return this;
    }
    public Configurator SetSaveSecreatKeyFunc(Action<string, byte[]> saveBytesFunc)
    {
        _saveSecretKey = saveBytesFunc;
        return this;
    }
    public Configurator SetReadSecretKeyFunc(Func<string, byte[]> readSecretKey)
    {
        _readSecretKey = readSecretKey;
        return this;
    }
    public Configurator SetConfigFile(Config config)
    {
        Config = config;
        return this;
    }
    public Configurator SetConfigFolder(string folder)
    {
        _folder = folder;
        return this;
    }
    public Configurator SetSecretkey(string secretKey)
    {
        _secretKey = secretKey;
        return this;
    }
    public bool HasConfig()
    {
        string filePath = Path.Combine(_folder, _configName);
        return File.Exists(filePath);
    }
    public string GetSecretKey()
    {
        string key = Crypt.Encoder.Decode(_readSecretKey(_secretKeyPath), Config.ConfigSecretKey); 
        return key;
    }
    private void SaveConfig()
    {
        var configJson = new ConfigJson()
        {
            PathDataBaseBytes = Crypt.Encoder.Encode(Config.PathDataBase, Config.ConfigSecretKey),
            ConfigSecretKey = Config.ConfigSecretKey
        };
        if (Config.Pincode is not null) configJson.PincodeBytes = Crypt.Encoder.Encode(Config.Pincode, Config.ConfigSecretKey);
        var configJsonString = JsonSerializer.Serialize(configJson, new JsonSerializerOptions() { WriteIndented = true });

        Directory.CreateDirectory(Path.Combine(_folder));
        string filePath = Path.Combine(_folder, _configName);

        File.WriteAllBytes(filePath, Encoding.UTF8.GetBytes(configJsonString));
    }
    private void SaveSecrectKey()
    {
        byte[] passwordBytes = Crypt.Encoder.Encode(_secretKey, Config.ConfigSecretKey);
        _saveSecretKey(_secretKeyPath, passwordBytes);
    }
}
