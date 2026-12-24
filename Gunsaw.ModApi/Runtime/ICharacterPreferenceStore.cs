namespace Gunsaw.ModApi.Runtime;

internal interface ICharacterPreferenceStore
{
    int GetInt(string key, int defaultValue);
    void SetInt(string key, int value);
    void Save();
}
