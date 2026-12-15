# 카나비 · KANABI

고양이와 함께 히라가나와 가타카나 기본 92자를 연습하는 Windows용 WPF 앱입니다.

## 시작하기

[Kanabi.exe 다운로드](../../raw/HEAD/Kanabi.exe) 후 쓰기 가능한 폴더에 저장해 실행하세요. 첫 학습은 Enter로 시작하고 숫자 1~3으로 답을 선택합니다. Esc로 마을에 돌아옵니다. 창을 최소화하면 고양이가 표시됩니다.

카드에서 **글자 듣기**와 **단어 듣기**를 누르면 일본어 음성이 재생됩니다. 음원은 실행 파일에 포함되어 오프라인에서 들을 수 있습니다. 복습에 듣기 문제가 나오면 **소리 듣기**를 누르세요.

**달력**에는 날짜별 문제 수와 정답·오답 수가 표시됩니다. **글자별 기록**에서 각 글자의 결과를 볼 수 있고 **이날 푼 글자 다시 풀기**에서 맞힌 글자와 틀린 글자를 함께 복습합니다. 날짜별 기록은 이 버전부터 쌓입니다. 기존 진도는 유지되며 기록은 실행 파일 옆 `study.xml`에 저장됩니다.

<a id="speaking"></a>

## 말하기 연습

1. 이 저장소에서 **Code → Download ZIP**을 선택하고 쓰기 가능한 폴더에 압축을 풉니다.
2. `setup-speaking.cmd`를 한 번 실행합니다. `Kanabi speaking practice is ready.`가 뜨면 설치가 끝난 것입니다.
3. `Kanabi.exe`의 학습 카드나 도감 카드에서 **말해 보기**를 누르고 예시 단어를 읽습니다. **녹음 완료**를 누르거나 5초를 기다리면 인식된 단어와 일치 여부가 표시됩니다.

음성 인식 모델은 처음 한 번 내려받으며 크기는 약 190MB입니다. 이후 녹음은 PC에서 처리되고 임시 녹음 파일은 인식 후 삭제됩니다. 마이크를 사용할 수 없다면 Windows의 입력 장치 설정과 데스크톱 앱 마이크 접근을 확인하세요. 아주 짧은 단어는 다르게 받아쓸 수 있습니다. 결과는 받아쓰기 일치 여부를 보여줍니다.

## 빌드

.NET Framework 4.x 및 WPF가 설치된 64비트 Windows에서 PowerShell로 실행합니다.

```powershell
.\build.ps1
Start-Process .\Kanabi.exe -ArgumentList '--test' -Wait -PassThru
```

테스트 종료 코드 0은 성공입니다.

일본어 음성 **VOICEVOX:ずんだもん**. [VOICEVOX](https://voicevox.hiroshiba.jp/product/zundamon/) · [음성 이용 약관](https://zunko.jp/con_ongen_kiyaku.html)

말하기 인식은 [whisper.cpp](https://github.com/ggml-org/whisper.cpp)를 사용합니다. [모바일 개발 계획](MOBILE-PLAN.md)
