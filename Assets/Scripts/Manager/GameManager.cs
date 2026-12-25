using Cysharp.Threading.Tasks;

public class GameManager : MonoSingleton<GameManager>
{
    /// <summary>
    /// 拉起所有游戏业务
    /// </summary>
    /// <returns></returns>
    public UniTask InitGame()
    {
        return UniTask.CompletedTask;
    }
}