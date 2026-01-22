using Python.Runtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class LocalLLMManager : MonoBehaviour
{
    private SemaphoreSlim _semaphoreSlim;
    string _streamingPath = Application.streamingAssetsPath;

    private void Awake()
    {
        _semaphoreSlim = new SemaphoreSlim(1, 1);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Reply();
        }
    }

    private string LlamaPython()
    {
        string path = _streamingPath + "/GGUF/" + "Llama-3-ELYZA-JP-8B-q4_k_m.gguf";
        string systemContent = "あなたはユーザーのアシスタントです。";
        string userContent = "役に立つ情報を何か提供してください。";
        using (Py.GIL())
        {
            using dynamic sample = Py.Import("localLLMPython");
            using dynamic result = sample.localLlmPython(path, systemContent, userContent, 100);
            return result;
        }
    }

    public async void Reply()
    {
        IntPtr? state = null;
        try
        {
            await _semaphoreSlim.WaitAsync(destroyCancellationToken);
            state = PythonEngine.BeginAllowThreads();
            string resultText = await Task.Run(() => LlamaPython());
            Debug.Log(resultText);
        }
        catch (OperationCanceledException e) when (e.CancellationToken != destroyCancellationToken)
        {
            Debug.Log("回答の生成に失敗しました");
            throw;
        }
        finally
        {
            if (state.HasValue)
            {
                PythonEngine.EndAllowThreads(state.Value);
            }
            _semaphoreSlim.Release();
        }
    }

}
