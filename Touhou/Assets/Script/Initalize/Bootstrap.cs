using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Danmaku
{
    public sealed class Bootstrap : MonoBehaviour
    {
        [SerializeField] private string _label = "Common";
        [SerializeField] private string _nextScene = "TitleScene";
        void Start()
        {
            LoadAsync().Forget();
        }

        async UniTaskVoid LoadAsync()
        {
            await PoolAsset.PreloadLabelAsync(_label);
            SceneManager.LoadScene(_nextScene);
        }
    }
}