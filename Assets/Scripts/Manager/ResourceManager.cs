using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class ResourceManager : SharpSingleton<ResourceManager>
{
    private IResource iResource;

    protected override void Initialize()
    {
        iResource = null;
    }

    public UniTask<T> LoadAsync<T>(string path) where T : Object
    {
        return iResource.LoadAsync<T>(path);
    }
}

public interface IResource
{
    UniTask<T> LoadAsync<T>(string path) where T : Object;
}

public class LegacyResource : IResource
{
    public async UniTask<T> LoadAsync<T>(string identifier) where T : Object
    {
        ResourceRequest request = Resources.LoadAsync<T>(identifier);
        await request;
        if (request.isDone)
        {
            return (T)request.asset;
        }

        return null;
    }
}

public class AssetBundleResource : IResource
{
    public UniTask<T> LoadAsync<T>(string identifier) where T : Object
    {
        throw new System.NotImplementedException();
    }
}

public class AddressablesResource : IResource
{
    public async UniTask<T> LoadAsync<T>(string identifier) where T : Object
    {
        var handle = Addressables.LoadAssetAsync<T>(identifier);
        await handle;
        throw new System.NotImplementedException();
    }
}

public class YooAssetResource : IResource
{
    public UniTask<T> LoadAsync<T>(string identifier) where T : Object
    {
        throw new System.NotImplementedException();
    }
}