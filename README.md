# 카나비 · KANABI

고양이와 함께 히라가나와 가타카나 기본 92자를 연습하는 Windows용 WPF 앱입니다.

## 시작하기

[Kanabi.exe 다운로드](../../raw/HEAD/Kanabi.exe) 후 쓰기 가능한 폴더에 저장해 실행하세요. 첫 학습은 Enter로 시작하고 숫자 1~3으로 답을 선택합니다. Esc로 마을에 돌아옵니다. 창을 최소화하면 고양이가 표시됩니다.

학습 기록은 실행 파일 옆 study.xml에 저장됩니다. 일본어 듣기에는 Windows 데스크톱용 일본어 음성이 필요합니다.

## 빌드

.NET Framework 4.x 및 WPF가 설치된 64비트 Windows에서 PowerShell로 실행합니다.

```powershell
.\build.ps1
Start-Process .\Kanabi.exe -ArgumentList '--test' -Wait -PassThru
```

테스트 종료 코드 0은 성공입니다.
