# (C# 코딩) 그림판
## 개요
- C# 프로그래밍 학습
- 1줄 소개: 마우스를 이용하여 도형을 그리고 이미지를 저장 및 불러올 수 있는 그림판 프로그램
- 사용한 플랫폼: 
  - C#, .NET Windows Forms, Visual Studio, GitHub
- 사용한 컨트롤:
  - Label, Button, ComboBox, TrackBar, PictureBox
- 사용한 기술과 구현한 기능:
  - Visual Studio를 이용한 UI 디자인
  - Bitmap과 Graphics 객체를 이용한 그림 그리기 기능 구현
  - Mouse 이벤트를 이용한 드래그 기반 도형 그리기 처리
  - ComboBox를 이용한 색상 선택 기능 구현
  - TrackBar를 이용한 선 두께 조절 기능 구현
  - SaveFileDialog를 이용한 이미지 저장 기능 구현
  - OpenFileDialog를 이용한 이미지 불러오기 기능 구현


## 실행 화면 (과제1)

![실행화면](img/1.png)

- 구현한 내용 (위 그림 참조)
  - Label을 이용하여 프로그램 제목 표시
  - Button을 이용하여 직선, 사각형, 원 도형 선택 기능 구현
  - ComboBox를 이용하여 색상 선택 기능 구현 (검정, 빨강, 파랑, 초록)
  - TrackBar를 이용하여 선 두께 조절 기능 구현
  - PictureBox를 이용하여 그림이 그려지는 캔버스 영역 구성




## 실행 화면 (과제2)

![실행화면](img/2.png)

- 구현한 내용 (위 그림 참조)
  - MouseDown, MouseMove, MouseUp 이벤트를 활용하여 마우스 드래그 기반으로 도형을 그리는 기능을 구현하였다. 
  - Bitmap과 Graphics 객체를 이용하여 실제 캔버스에 도형을 그리도록 처리하였으며, 직선, 사각형, 원을 선택에 따라 다르게 그릴 수 있도록 구현하였다. 
  - Paint 이벤트를 이용하여 드래그 중에는 점선 형태로 미리보기가 나타나도록 하여 사용자 편의성을 높였다.
