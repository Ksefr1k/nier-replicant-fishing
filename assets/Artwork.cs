using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

// Draw each Windows icon size independently so the float stays legible at 16 px.
class Artwork
{
    static Color C(int rgb) { return Color.FromArgb(255, rgb>>16, (rgb>>8)&255, rgb&255); }
    static void Disc(Graphics g,int color,float x,float y,float w,float h)
    {
        using(var b=new SolidBrush(C(color)))g.FillEllipse(b,x,y,w,h);
    }
    static void Arc(Graphics g,int color,float weight,float x,float y,float w,float h,float from,float sweep)
    {
        using(var p=new Pen(C(color),weight)){
            p.StartCap=p.EndCap=LineCap.Round;
            g.DrawArc(p,x,y,w,h,from,sweep);
        }
    }
    static Bitmap Draw(int size)
    {
        bool tiny=size<=24;
        bool small=size<=40;
        int n=Math.Max(1024,size*8);
        var result=new Bitmap(size,size,PixelFormat.Format32bppArgb);
        using(var big=new Bitmap(n,n,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(big))
        using(var path=new GraphicsPath()){
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.ScaleTransform(n/256f,n/256f);
            path.AddArc(4,4,108,108,180,90);path.AddArc(144,4,108,108,270,90);
            path.AddArc(144,144,108,108,0,90);path.AddArc(4,144,108,108,90,90);path.CloseFigure();
            using(var sky=new LinearGradientBrush(new Point(0,4),new Point(0,252),C(0x244962),C(0x0B1528)))g.FillPath(sky,path);
            g.SetClip(path);
            if(!tiny){
                Disc(g,0xFFD49A,32,49,73,73);
                using(var b=new SolidBrush(C(0x37667A)))g.FillPolygon(b,new[]{new Point(0,99),new Point(42,86),new Point(86,102),new Point(123,80),new Point(176,106),new Point(239,71),new Point(256,80),new Point(256,156),new Point(0,156)});
                using(var b=new SolidBrush(C(0x15344C)))g.FillPolygon(b,new[]{new Point(0,95),new Point(53,115),new Point(88,108),new Point(142,125),new Point(210,108),new Point(256,92),new Point(256,164),new Point(0,164)});
            }
            using(var sea=new LinearGradientBrush(new Point(0,133),new Point(0,252),C(0x105063),C(0x09172C)))g.FillRectangle(sea,0,133,256,123);
            if(!small){
                Disc(g,0xA8E8DC,112,38,5,5);Disc(g,0xA8E8DC,205,64,4,4);
                Disc(g,0xFBD897,28,139,49,3);Disc(g,0xE5A778,44,148,27,3);
            }
            Arc(g,0x48CABA,tiny?12:7,23,154,210,65,194,153);
            var origin=g.Save();
            g.TranslateTransform(125,142);g.RotateTransform(27);
            if(tiny)g.ScaleTransform(1.16f,1.08f);
            using(var p=new Pen(C(0x0A2235),tiny?29:22)){
                p.StartCap=LineCap.Round;g.DrawLine(p,0,-118,0,-33);}
            using(var p=new Pen(C(0xFE8457),tiny?18:12)){
                p.StartCap=LineCap.Round;g.DrawLine(p,0,-118,0,-33);}
            if(!tiny)using(var p=new Pen(C(0xFFE9C7),12))g.DrawLine(p,0,-96,0,-82);
            Disc(g,0x082436,-56,-69,112,139);
            using(var body=new GraphicsPath()){
                body.AddEllipse(-49,-62,98,125);
                g.SetClip(body,CombineMode.Intersect);
                using(var paint=new LinearGradientBrush(new Point(-49,0),new Point(49,0),C(0xFFAC68),C(0xFA493C)))g.FillRectangle(paint,-50,-65,100,132);
                using(var paint=new LinearGradientBrush(new Point(-49,0),new Point(49,0),C(0xFFF9E5),C(0xA8EFE7)))g.FillRectangle(paint,-50,-10,100,75);
                if(!tiny)Arc(g,0xFFEBD0,6,-36,-49,71,100,210,36);
            }
            g.Restore(origin);
            using(var bottom=new SolidBrush(C(0x0E3347)))g.FillEllipse(bottom,63,187,130,34);
            Arc(g,0x91FFDF,tiny?15:9,59,153,137,37,8,165);
            Arc(g,0x43D4C1,tiny?11:7,23,154,210,65,5,169);
            g.ResetClip();
            if(!small)using(var border=new Pen(C(0x417285),2))g.DrawPath(border,path);
            using(var down=Graphics.FromImage(result)){
                down.InterpolationMode=InterpolationMode.HighQualityBicubic;
                down.PixelOffsetMode=PixelOffsetMode.Half;
                down.DrawImage(big,new Rectangle(0,0,size,size),0,0,n,n,GraphicsUnit.Pixel);
            }
        }
        return result;
    }

    static void Main(){
        int[] sizes={16,20,24,32,40,48,64,96,128,256};
        using(var file=new BinaryWriter(File.Create("assets/Fishing.ico"))){
            file.Write((ushort)0);file.Write((ushort)1);file.Write((ushort)sizes.Length);
            int offset=6+16*sizes.Length;
            foreach(int s in sizes)using(var bmp=Draw(s))using(var m=new MemoryStream()){
                if(s==256)bmp.Save("assets/Fishing.png",ImageFormat.Png);
                if(s>=64)bmp.Save(m,ImageFormat.Png);
                else{
                    var w=new BinaryWriter(m);
                    w.Write(40);w.Write(s);w.Write(2*s);w.Write((ushort)1);w.Write((ushort)32);
                    w.Write(0);w.Write(s*s*4);w.Write(new byte[16]);
                    for(int y=s-1;y>=0;y--)for(int x=0;x<s;x++)w.Write(bmp.GetPixel(x,y).ToArgb());
                    int stride=((s+31)/32)*4;
                    for(int y=s-1;y>=0;y--){
                        var mask=new byte[stride];
                        for(int x=0;x<s;x++)if(bmp.GetPixel(x,y).A==0)mask[x/8]|=(byte)(128>>(x%8));
                        w.Write(mask);
                    }
                }
                file.Write((byte)s);file.Write((byte)s);file.Write((ushort)0);
                file.Write((ushort)1);file.Write((ushort)32);file.Write((int)m.Length);file.Write(offset);
                long pos=file.BaseStream.Position;file.BaseStream.Position=offset;
                file.Write(m.ToArray());offset+=(int)m.Length;file.BaseStream.Position=pos;
            }
        }
    }
}

