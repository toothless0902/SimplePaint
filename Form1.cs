using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace SimplePaint
{
    public partial class Form1 : Form
    {
        enum ToolType{ Line, Rectangle, Circle }  // 사용할도형타입
        
        private Bitmap canvasBitmap;          // 실제그림이저장되는비트맵
        private Graphics canvasGraphics;      // 비트맵위에그리기위한객체
       
        private bool isDrawing = false;       // 현재드래그중인지여부
        private Point startPoint;             // 드래그시작점
        private Point endPoint;               // 드래그끝점
       
        private ToolType currentTool= ToolType.Line;  // 현재선택된도형
        private Color currentColor = Color.Black;      // 현재색상
        private int currentLineWidth = 2;// 현재선두께
        private int originalPicCanvasTop;
        private float zoomFactor = 1.0f;
        private int originalPicCanvasLeft;

        public Form1()
        {
            InitializeComponent();

            // 캔버스초기화
            canvasBitmap = new Bitmap(picCanvas.Width, picCanvas.Height);
            canvasGraphics = Graphics.FromImage(canvasBitmap);
            canvasGraphics.Clear(Color.White);   // 캔버스를흰색으로초기화
            picCanvas.Image = canvasBitmap;   // 그린그림을화면(PictureBox)에표시

            // 마우스이벤트연결
            picCanvas.MouseDown += PicCanvas_MouseDown;
            picCanvas.MouseMove += PicCanvas_MouseMove;
            picCanvas.MouseUp += PicCanvas_MouseUp;

            picCanvas.Paint += PicCanvas_Paint;
            picCanvas.MouseWheel += picCanvas_MouseWheel;
            picCanvas.MouseEnter += (s, e) => picCanvas.Focus();
            picCanvas.SizeMode = PictureBoxSizeMode.StretchImage;

            // 도형선택버튼이벤트연결
            btnLine.Click += btnLine_Click;
            btnRectangle.Click += btnRectangle_Click;
            btnCircle.Click += btnCircle_Click;
            btnSaveFile.Click += btnSaveFile_Click;
            btnOpenFile.Click += btnOpenFile_Click;

            // 색상콤보박스이벤트연결
            cmbColor.SelectedIndexChanged += cmbColor_SelectedIndexChanged;
            cmbColor.SelectedIndex = 0;  // 기본값: Black

            // 선두께트랙바이벤트연결
            trbLineWidth.Minimum = 1;    // 최소값
            trbLineWidth.Maximum = 10;   // 최대값
            trbLineWidth.Value = 5;
            trbLineWidth.ValueChanged += trbLineWidth_ValueChanged;
            // 이미지 좌우 이동 슬라이드바 설정
            originalPicCanvasLeft = picCanvas.Left;

            trbMove.Minimum = -300;
            trbMove.Maximum = 300;
            trbMove.Value = 0;
            trbMove.TickFrequency = 50;
            trbMove.ValueChanged += trbMove_ValueChanged;

            originalPicCanvasTop = picCanvas.Top;

            trbMoveY.Minimum = -300;
            trbMoveY.Maximum = 300;
            trbMoveY.Value = 0;
            trbMoveY.TickFrequency = 50;
            trbMoveY.ValueChanged += trbMoveY_ValueChanged;




        }
        private void PicCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            isDrawing = true;             // 드래그시작
            // 컨트롤 좌표를 비트맵(실제 이미지) 좌표로 변환하여 시작점 저장
            startPoint = MapToBitmap(e.Location);
        }
        
        private void PicCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;       // 그림그리기와상관없는마우스움직임은무시
            // 비트맵 좌표로 변환하여 현재위치갱신
            endPoint = MapToBitmap(e.Location);
            // picCanvas를다시그려라(Paint 이벤트를발생시킨다)
            picCanvas.Invalidate();       // 화면다시그리기(미리보기)        
        }

        private void PicCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;     // 그림그리기와상관없는마우스움직임은무시
            
            isDrawing = false;          // 드래그종료
            endPoint = MapToBitmap(e.Location);
            
            // 실제비트맵에도형그리기(확정) - bitmap 좌표를 사용
            using (Pen pen = new Pen(currentColor, currentLineWidth))
            {
                DrawShape(canvasGraphics, pen, startPoint, endPoint);
            }
            
            picCanvas.Invalidate();     // 다시그려서결과반영, Paint 이벤트발생
        }

        private void PicCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (!isDrawing) return;
            // 점선펜(미리보기용) - 미리보기는 컨트롤 좌표계에 맞춰 그려야 함
            using (Pen previewPen = new Pen(currentColor, Math.Max(1, (int)(currentLineWidth * zoomFactor))))
            {
                previewPen.DashStyle = DashStyle.Dash;
                // 비트맵 좌표인 startPoint/endPoint를 컨트롤(화면) 좌표로 변환
                Point ctrlP1 = MapToControl(startPoint);
                Point ctrlP2 = MapToControl(endPoint);
                DrawShape(e.Graphics, previewPen, ctrlP1, ctrlP2);
            }
        }

        // 컨트롤 좌표를 비트맵(실제 이미지) 좌표로 변환
        private Point MapToBitmap(Point controlPoint)
        {
            if (canvasBitmap == null) return controlPoint;
            int bx = (int)(controlPoint.X / zoomFactor);
            int by = (int)(controlPoint.Y / zoomFactor);
            bx = Math.Clamp(bx, 0, Math.Max(0, canvasBitmap.Width - 1));
            by = Math.Clamp(by, 0, Math.Max(0, canvasBitmap.Height - 1));
            return new Point(bx, by);
        }

        // 비트맵 좌표를 컨트롤(픽처박스) 좌표로 변환
        private Point MapToControl(Point bitmapPoint)
        {
            return new Point((int)(bitmapPoint.X * zoomFactor), (int)(bitmapPoint.Y * zoomFactor));
        }
        private void DrawShape(Graphics g, Pen pen, Point p1, Point p2)
        {
            Rectangle rect = GetRectangle(p1, p2);
            switch (currentTool)
            {
                case ToolType.Line:
                    g.DrawLine(pen, p1, p2);
                    break;
                case ToolType.Rectangle:
                    g.DrawRectangle(pen, rect);
                    break;
                case ToolType.Circle:
                    g.DrawEllipse(pen, rect);
                    break;
            }
        }

        private Rectangle GetRectangle(Point p1, Point p2)
        {
            return new Rectangle(
            Math.Min(p1.X, p2.X),
            Math.Min(p1.Y, p2.Y),
            Math.Abs(p1.X - p2.X),
            Math.Abs(p1.Y - p2.Y)
            );
        }

        private void btnLine_Click(object sender, EventArgs e)
        {
            currentTool = ToolType.Line;
        }
        private void btnRectangle_Click(object sender, EventArgs e)
        {
            currentTool = ToolType.Rectangle;
        }
        private void btnCircle_Click(object sender, EventArgs e)
        {
            currentTool = ToolType.Circle;
        }

        private void cmbColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbColor.SelectedIndex)
            {
                case 0: // Black 검정
                    currentColor = Color.Black;
                    break;
                case 1: // Red 빨강
                    currentColor = Color.Red;
                    break;
                case 2: // Blue 파랑
                    currentColor = Color.Blue;
                    break;
                case 3: // Green 녹색
                    currentColor = Color.Green;
                    break;
                default:
                    currentColor = Color.Black;
                    break;
            }
        }
        private void trbLineWidth_ValueChanged(object sender, EventArgs e)
        {
            currentLineWidth = trbLineWidth.Value;
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string ext = System.IO.Path.GetExtension(sfd.FileName).ToLower();

                if (ext == ".png")
                {
                    canvasBitmap.Save(sfd.FileName, ImageFormat.Png);
                }
                else if (ext == ".jpg")
                {
                    canvasBitmap.Save(sfd.FileName, ImageFormat.Jpeg);
                }
                else if (ext == ".bmp")
                {
                    canvasBitmap.Save(sfd.FileName, ImageFormat.Bmp);
                }
            }
        }
        private void trbMove_ValueChanged(object sender, EventArgs e)
        {
            picCanvas.Left = originalPicCanvasLeft + trbMove.Value;
        }
        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Image loadedImage = Image.FromFile(ofd.FileName);

                // 🔥 기존 Graphics 제거
                if (canvasGraphics != null)
                    canvasGraphics.Dispose();

                // 🔥 핵심: 이미지 → Bitmap으로 캔버스 교체
                canvasBitmap = new Bitmap(loadedImage);

                // 🔥 다시 Graphics 연결 (이게 제일 중요)
                canvasGraphics = Graphics.FromImage(canvasBitmap);

                // 🔥 PictureBox에 연결
                picCanvas.Image = canvasBitmap;

                // 크기 맞춤
                picCanvas.Width = canvasBitmap.Width;
                picCanvas.Height = canvasBitmap.Height;

                // 위치 초기화
                picCanvas.Left = originalPicCanvasLeft;
                picCanvas.Top = originalPicCanvasTop;

                // 확대 초기화
                zoomFactor = 1.0f;

                picCanvas.Invalidate();
            }
        }
        private void picCanvas_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta > 0)
                zoomFactor += 0.1f;
            else
                zoomFactor -= 0.1f;

            if (zoomFactor < 0.2f)
                zoomFactor = 0.2f;

            if (zoomFactor > 3.0f)
                zoomFactor = 3.0f;

            ApplyZoom();
        }
        private void ApplyZoom()
        {
            if (canvasBitmap == null) return;

            picCanvas.Width = (int)(canvasBitmap.Width * zoomFactor);
            picCanvas.Height = (int)(canvasBitmap.Height * zoomFactor);

            picCanvas.Invalidate();
        }

        private void trbMoveY_ValueChanged(object sender, EventArgs e)
        {
            picCanvas.Top = originalPicCanvasTop + trbMoveY.Value;
        }
    }
}
