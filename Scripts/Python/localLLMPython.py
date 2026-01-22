import time
from typing import Optional
from llama_cpp import Llama

# モデルをキャッシュ（同一モデルパスならロード1回）
_MODEL_PATH: Optional[str] = None
_MODEL: Optional[Llama] = None

def _get_model(model_path: str, n_ctx: int = 1024) -> Llama:
    global _MODEL_PATH, _MODEL
    if _MODEL is None or _MODEL_PATH != model_path:
        _MODEL = Llama(
            model_path=model_path,
            chat_format="llama-3",
            n_ctx=n_ctx,
        )
        _MODEL_PATH = model_path
    return _MODEL

def localLlmPython(modelPath: str, systemContent: str, userContent: str, maxTokens: int) -> str:
    
    if not modelPath:
        raise ValueError("modelPath is empty.")
    if maxTokens is None or int(maxTokens) <= 0:
        raise ValueError(f"maxTokens must be > 0. got: {maxTokens}")

    model = _get_model(modelPath, n_ctx=1024)

    # 毎回違うseed（32bit範囲）
    seed = int(time.time_ns() % (2**31 - 1))

    try:
        response = model.create_chat_completion(
            messages=[
                {"role": "system", "content": systemContent or ""},
                {"role": "user", "content": userContent or ""},
            ],
            max_tokens=int(maxTokens),
            temperature=0.9,
            top_p=0.9,
            top_k=40,
            repeat_penalty=1.1,
            seed=seed,
        )
        return response["choices"][0]["message"]["content"]
    except Exception as e:
        # Unity側ログで原因特定しやすいように情報を付与
        raise RuntimeError(f"localLlmCppPython failed: {e}") from e
