using Windows.Media.Control;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;

class Art
{
    static int style = 2;
    static Graphics g;
    const int k = 0x181521, h = 0x262331, j = 0x393342, l = 0x544a50, f = 0xffdbc4, s = 0xf3b695, d = 0xbe746b, n = 0x151c38, b = 0x303f6c, u = 0x414f78, w = 0xf5efe4, p = 0xf99891;
    static SolidBrush brush(int c)
    {
        return new SolidBrush(Color.FromArgb(c >> 16, c >> 8 & 255, c & 255));
    }

    static void r(int c, int x, int y, int a, int z)
    {
        using (var q = brush(c))
            g.FillRectangle(q, x, y, a, z);
    }

    static void poly(int c, params int[] v)
    {
        Point[] a = new Point[v.Length / 2];
        for (int i = 0; i < a.Length; i++)
            a[i] = new Point(v[i * 2], v[i * 2 + 1]);
        using (var q = brush(c))
            g.FillPolygon(q, a);
    }

    static void el(int c, int x, int y, int a, int z)
    {
        using (var q = brush(c))
            g.FillEllipse(q, x, y, a, z);
    }

    static void head(int m)
    {
        int jaw = m == 0 ? 34 : 36;
        poly(k, -17, 19, -18, 32, -13, 30, -15, 36, -6, 33, 8, 34, 16, 37, 14, 31, 19, 32, 16, 21);
        el(k, -20, 2, 40, 29);
        el(k, -17, 9, 34, 23);
        el(k, -18, 21, 36, 9);
        el(s, -17, 22, 34, 7);
        poly(k, -16, 12, 15, 12, 15, 27, 10, 32, 4, jaw + 1, -4, jaw + 1, -12, 32, -16, 27);
        poly(s, -15, 13, 14, 13, 14, 27, 9, 32, 4, jaw, -4, jaw, -11, 31, -15, 27);
        poly(f, -14, 14, 11, 14, 12, 27, 8, 32, 3, jaw, -4, jaw, -11, 31, -14, 27);
        if (m == 0)
            el(f, -15, 13, 29, 21);
        for (int i = 0; i < 2; i++)
        {
            int x = i == 0 ? -11 : 4;
            if (style > 1)
            {
                int leftEye = i == 0 ? -11 : 5;
                int x0 = leftEye + (i == 0 ? 1 : 0);
                if (act == 8 || ((act == 0 || act == 6 || act == 9 || act == 10) && t == 23))
                {
                    r(k, x0 - 1, 25, 7, 1);
                    continue;
                }

                if (act == 2 || act == 3)
                {
                    r(k, x0 + 1, 24, 3, 3);
                    continue;
                }

                if (act == 0 && look != 0)
                {
                    r(0xfff5eb, x0 - 1, 24, 7, 3);
                    x0 += look;
                }

                bool brown = style == 3;
                r(brown ? 0x392320 : 0x201d20, x0, 23, 5, 4);
                r(brown ? 0x50302a : 0x302d30, x0 + 1, 27, 3, 1);
                r(brown ? 0x684034 : 0x363235, x0 + 1, 25, 3, 1);
                r(brown ? 0x956248 : 0x635c5b, x0 + 1, 26, 3, 1);
                r(0xfff9f1, x0 + 1, 24, 2, 1);
                r(0xffefe4, x0 + 3, 26, 1, 1);
                r(0x211b1d, x0 - 1, 23, 7, 1);
                r(0xffb2a5, i == 0 ? -13 : 7, 28, 5, 1);
                r(0xf29391, i == 0 ? -12 : 8, 28, 1, 2);
                r(0xf29391, i == 0 ? -10 : 10, 28, 1, 2);
                continue;
            }

            if (m == 0)
            {
                int dx = i == 0 ? -10 : 5;
                int size = 4;
                int left = dx + (i == 0 ? 4 - size : 0);
                r(k, left, 23, size, size + 1);
                r(0x84565a, left + 1, 23 + size, size - 2, 1);
                r(0xffffff, left + 1, 24, 1, 1);
                r(0xffb29e, i == 0 ? -12 : 6, 28, 4, 1);
            }
            else
            {
                int y = 23;
                r(0xbd806f, x - 1, y - 4, 6, 1);
                r(h, x, y - 4, 5, 1);
                r(w, x, y, 6, 3);
                r(k, x - 1, y, 7, 1);
                r(k, x + (i == 0 ? -1 : 5), y - 1, 2, 1);
                r(k, x + 1, y, 4, 3);
                r(0x87534b, x + 2, y + 2, 2, 1);
                r(w, x + 2, y + 1, 1, 1);
                r(s, x + 1, y + 3, 4, 1);
                if (m == 1)
                    r(0xffb29c, x - 1, 27, 5, 1);
            }
        }

        if (m != 0)
        {
            r(s, -2, 27, 1, 2);
            r(d, -2, 28, 2, 1);
        }

        if (style == 1)
            r(0x914e4a, -2, 30, 3, 1);
        else
            r(0xaa6564, -1, 31, 2, (act == 4 || act == 5) ? 2 : 1);
        if (m != 0)
            r(0xffa694, -2, 32, 3, 1);
        if (act != 1)
        {
            r(0, -10, 20, 5, 1);
            r(0, 5, 20, 5, 1);
        } // loose curtain fringe

        poly(k, -19, 25, -21, 16, -19, 9, -16, 6, -12, 3, -5, 1, 0, 2, 5, 1, 12, 3, 18, 8, 20, 18, 17, 27, 14, 29, 13, 21, 10, 17, 12, 23, 7, 20, 1, 13, -1, 11, -3, 17, -9, 22, -7, 17, -13, 22, -14, 28);
        poly(h, -19, 21, -19, 12, -15, 7, -9, 3, -2, 3, 0, 6, -4, 12, -7, 17, -13, 20, -10, 16, -16, 19, -17, 24);
        poly(h, 0, 6, 4, 2, 12, 4, 17, 9, 19, 16, 16, 23, 14, 17, 10, 14, 9, 18, 5, 15, 2, 11);
        poly(j, -18, 15, -15, 8, -8, 4, -2, 5, -7, 7, -13, 14, -11, 10);
        poly(j, 1, 6, 5, 3, 12, 5, 16, 10, 10, 7, 13, 12, 6, 8);
        poly(j, -11, 16, -6, 9, -2, 7, -5, 13);
        poly(k, -5, 8, -3, 15, 0, 19, -2, 14, -2, 9);
        poly(h, 6, 9, 3, 16, -2, 22, 1, 17, 3, 10);
        poly(k, -17, 14, -21, 21, -18, 20, -22, 25, -15, 22);
        poly(h, 14, 12, 22, 20, 19, 20, 22, 24, 16, 22);
        poly(k, -17, 12, -15, 5, -8, 1, 1, 3, -10, 4);
        poly(j, 4, 3, 12, 2, 18, 8, 12, 5);
        r(l, -14, 9, 3, 1);
        r(l, -11, 7, 4, 1);
        r(l, 6, 6, 4, 1);
        r(l, 10, 7, 2, 1);
        if (m != 0)
        {
            poly(k, -19, 17, -22, 22, -19, 20, -18, 24);
            poly(k, 12, 7, 16, 6, 19, 9, 16, 8, 18, 12);
            r(w, 15, 27, 1, 2);
        }
    }

    static bool quietSleep;
    public static Bitmap person(int action, int phase, int dir, bool quiet = false)
    {
        quietSleep = quiet;
        int m = 0;
        act = action;
        t = phase;
        look = dir;
        Bitmap a = new Bitmap(80, 64);
        g = Graphics.FromImage(a);
        g.TranslateTransform(40, 6);
        g.PixelOffsetMode = PixelOffsetMode.Half;
        int[] edge =
        {
            15,
            16,
            17,
            19,
            21,
            22,
            22,
            23,
            23,
            23,
            23,
            23,
            24,
            24,
            24,
            24,
            24,
            24,
            24,
            24,
            24,
            24,
            24
        };
        for (int row = 0; row < edge.Length; row++)
        {
            int y = 35 + row, ww = edge[row], inner = row == 0 ? 0 : Math.Min(ww - 1, edge[row - 1]);
            r(k, -ww, y, 2 * ww, 1);
            if (inner > 0)
                r(b, -inner, y, inner * 2, 1);
        }

        for (int i = -1; i <= 1; i += 2)
        {
            var save = g.Save();
            g.ScaleTransform(i, 1);
            poly(n, 14, 58, 15, 49, 16, 47, 16, 52, 18, 58);
            poly(u, 13, 39, 20, 40, 21, 43, 19, 41);
            r(w, 17, 51, 6, 3);
            r(n, 17, 54, 6, 4);
            g.Restore(save);
        }

        r(w, -14, 45, 28, 7);
        r(0xad223f, -14, 52, 28, 6);
        r(n, -11, 42, 2, 8);
        r(n, 9, 42, 2, 8);
        r(u, -11, 43, 1, 5);
        r(u, 9, 43, 1, 5);
        g.ResetTransform();
        g.TranslateTransform(40, 6);
        if (act == 0 || act == 6 || act == 8 || act == 10 || act == 1 || act == 7)
            g.TranslateTransform(0, (act == 10 ? t % 8 < 4 : t % 16 < 8) ? 1 : 0);
        if (act == 8 || act == 7 || act == 9)
            g.TranslateTransform(0, 2);
        el(k, -25, -5, 50, 44);
        el(b, -24, -4, 48, 42);
        el(0x475986, -22, -4, 44, 39);
        el(b, -23, -2, 46, 40);
        el(n, -22, 0, 44, 37);
        poly(n, -21, 26, -16, 35, -2, 39, 10, 37, 21, 30, 0, 31);
        var face = g.Save();
        g.ResetTransform();
        g.TranslateTransform(40, 6);
        // small shadow under the chin
        poly(k, -6, 35, 6, 35, 6, 39, 0, 43, -6, 39);
        poly(0xd98e78, -5, 35, 4, 35, 4, 39, 0, 42, -4, 39);
        poly(s, -4, 37, 3, 37, 2, 40, 0, 41, -4, 39);
        g.Restore(face);
        head(m);
        mood();
        g.ResetTransform();
        g.TranslateTransform(40, 6);
        poly(k, 17, 32, 16, 38, 11, 42, 0, 44, -5, 41, 6, 37);
        poly(n, 16, 33, 15, 38, 10, 41, 1, 43, -3, 41, 7, 37);
        poly(b, 16, 33, 14, 38, 10, 40, 2, 42, 9, 38);
        poly(k, -17, 32, -10, 36, -5, 38, 5, 42, 0, 45, -11, 42, -16, 38);
        poly(n, -16, 33, -10, 37, -4, 39, 4, 42, 0, 44, -10, 41, -15, 38);
        poly(b, -16, 33, -12, 37, -6, 40, 0, 43, -10, 40, -15, 37);
        r(u, -14, 36, 2, 1);
        r(u, -12, 37, 2, 1);
        r(u, 12, 37, 2, 1);
        if (style > 0)
        {
            g.ResetTransform();
            g.TranslateTransform(40, 6);
            g.TranslateTransform(0, 1);
            r(0xc63451, -7, 45, 6, 2);
            r(n, -7, 48, 6, 2);
            r(n, 1, 45, 2, 5);
            r(n, 4, 45, 1, 5);
            r(n, 5, 49, 2, 1);
        }

        g.ResetTransform();
        prop();
        g.Dispose();
        return a;
    }

    public static int act, t, look;
    static void box(int x, int y, int width, int height, int col)
    {
        r(k, x + 1, y, width - 2, height);
        r(k, x, y + 1, width, height - 2);
        r(col, x + 1, y + 1, width - 2, height - 2);
    }

    static void hand(int x, int y)
    {
        el(k, x - 4, y - 3, 9, 8);
        el(s, x - 3, y - 2, 7, 6);
        el(f, x - 3, y - 2, 7, 5);
    }

    static void star(int x, int y, int c)
    {
        r(c, x - 2, y, 5, 1);
        r(c, x, y - 2, 1, 5);
        r(w, x, y, 1, 1);
    }

    static void sleeve(int x, int y, int side)
    {
        int end = 40 + side * 17;
        for (int pass = 0; pass < 2; pass++)
            for (int j = 0; j <= 16; j++)
            {
                int cx = x + (end - x) * j / 16, cy = y + (61 - y) * j / 16;
                if (pass == 0)
                    el(k, cx - 6, cy - 6, 13, 13);
                else
                    el(b, cx - 5, cy - 5, 11, 11);
            }

        el(n, x - 5, y - 4, 11, 10);
    }

    static void mood()
    {
        bool happy = act == 1, tasty = (act == 4 || act == 5) && t % 16 >= 6 && t % 16 <= 11;
        if (tasty)
        {
            int bite = t % 16;
            bool peak = bite >= 7 && bite <= 10;
            for (int i = -1; i <= 1; i += 2)
            {
                var save = g.Save();
                g.ScaleTransform(i, 1);
                r(f, 3, 20, 9, 10);
                r(0, 7, 20, 4, 1);
                r(0, 4, peak ? 21 : 20, 3, 1);
                if (peak)
                {
                    r(0, 3, 22, 2, 1);
                    if (bite == 8 || bite == 9)
                        r(0, 2, 23, 2, 1);
                    r(k, 8, 24, 2, 1);
                    r(k, 5, 25, 3, 1);
                    r(k, 4, 26, 6, 1);
                }
                else
                {
                    r(k, 4, 24, 7, 1);
                    r(0x362a2b, 5, 25, 5, 2);
                    r(0x786063, 6, 26, 3, 1);
                    r(w, 6, 25, 1, 1);
                }

                r(0xffaf9f, 7, 28, 5, 1);
                r(0xf89991, 8, 28, 1, 2);
                r(0xf89991, 10, 28, 1, 2);
                g.Restore(save);
            }

            r(f, -4, 30, 8, 3);
            r(0x94484c, -2, 30, 4, 1);
            r(0x94484c, 2, 29, 1, 1);
            r(0x94484c, -3, 29, 1, 1);
            return;
        }

        if (act == 6)
        {
            r(f, -3, 30, 6, 3);
            r(0xa76160, -1, 31, 2, 1);
            for (int x = -8; x <= 7; x += 15)
            {
                r(f, x - 3, 23, 7, 7);
                if (t == 11 || t == 12)
                {
                    r(k, x - 2, 25, 5, 1);
                    continue;
                }

                int dx = t < 7 || t > 25 ? 0 : 1;
                r(0xfff1de, x - 3, 25, 7, 2);
                r(k, x - 3, 24, 7, 1);
                r(0x302833, x - 2 + dx, 25, 4, 3);
                r(0x66545a, x - 2 + dx, 27, 4, 1);
                r(w, x - 2 + dx, 25, 1, 1);
                r(0xffbaa9, x - 2, 28, 4, 1);
            }

            return;
        }

        if (!happy)
            return;
        bool smiling = t >= 4 && t <= 12;
        for (int i = -1; i <= 1; i += 2)
        {
            var save = g.Save();
            g.ScaleTransform(i, 1);
            r(f, 3, 23, 9, 7);
            if (!smiling)
            {
                r(k, 4, 24, 7, 1);
                r(0x362a2b, 5, 25, 5, 2);
                r(0x786063, 6, 26, 3, 1);
                r(w, 6, 25, 1, 1);
            }
            else
            {
                r(f, 4, 20, 7, 1);
                r(0, 5, 20, 5, 1);
                r(0, 10, 21, 1, 1);
                r(k, 5, 25, 6, 1);
                r(k, 10, 26, 2, 1);
                r(k, 4, 26, 1, 1);
            }

            r(0xffb1a0, 7, 28, 5, 1);
            r(0xff988a, 9, 28, 1, 1);
            g.Restore(save);
        }

        r(f, -4, 29, 8, 4);
        int lip = 0x91494a;
        if (!smiling)
        {
            r(lip, -1, 31, 3, 1);
            r(lip, 2, 30, 1, 1);
        }
        else
        {
            r(lip, -2, 31, 4, 1);
            r(lip, -3, 30, 1, 1);
            r(lip, 2, 30, 2, 1);
        }
    }

    static void phone()
    {
        const int silver = 0xcbd1dc;
        box(32, 40, 16, 21, silver);
        r(0xf4f6ff, 33, 41, 14, 1);
        r(0x939ead, 46, 42, 1, 17);
        box(33, 41, 7, 7, 0xa3adbf);
        el(k, 34, 42, 3, 3);
        el(k, 37, 44, 2, 2);
        r(k, 34, 46, 2, 1);
        r(w, 38, 42, 1, 1);
        r(0xa4afbf, 37, 52, 6, 3);
        r(0xa4afbf, 38, 55, 4, 1);
        r(0xffffff, 40, 49, 2, 1);
        r(0xffffff, 41, 48, 2, 1);
        r(0xffffff, 37, 51, 6, 3);
        r(0xffffff, 38, 50, 2, 1);
        r(0xffffff, 41, 50, 2, 1);
        r(0xffffff, 38, 54, 4, 1);
        hand(31, 52);
        hand(49, 52);
    }

    static void pass(int x, int y, int a, int col, int ink)
    {
        var st = g.Save();
        g.TranslateTransform(x, y);
        g.RotateTransform(a);
        r(0x99a1b1, -9, -4, 19, 10);
        r(col, -9, -4, 18, 9);
        r(ink, -9, -4, 18, 1);
        r(0x777885, -8, -2, 6, 1);
        r(0xa3a4aa, -8, 0, 4, 1);
        r(0x777885, -8, 2, 5, 1);
        for (int z = 0; z < 4; z++)
            r(0x3c404d, 1 + 2 * z, -1, 1, 4);
        g.Restore(st);
    }

    static void laptop()
    {
        box(20, 46, 40, 17, 0xa4aaba);
        r(0xeaf0f8, 21, 47, 38, 14);
        pass(31, 53, -13, 0xfff9ee, 0x8a98af);
        pass(49, 53, 12, 0xfffdf7, 0xab6b62);
        pass(40, 56, -6, 0xfffefa, 0x52698c);
        r(0xfffefa, 32, 53, 8, 6);
        r(0x405985, 32, 56, 8, 1);
        r(0x405985, 32, 55, 1, 1);
        r(0x405985, 36, 55, 2, 1);
        r(0x405985, 35, 54, 2, 1);
        r(0x405985, 34, 53, 2, 1);
        r(0x405985, 36, 57, 2, 1);
        r(0x405985, 35, 58, 2, 1);
        box(18, 61, 44, 3, 0xd8dfe8);
    }

    static void prop()
    {
        int q = t % 8, beat = q < 4 ? 0 : 1;
        if (act == 4)
        {
            sleeve(26, 52 + beat, -1);
            sleeve(56, 46 + beat + ((t % 16 >= 6 && t % 16 <= 11) ? 4 : 0), 1);
        }

        if (act == 5)
        {
            sleeve(35, 53 + beat, -1);
            sleeve(55, 53 + beat, 1);
        }

        if (act == 7)
        {
            sleeve(29, 53, -1);
            sleeve(51, 52 + beat, 1);
        }

        if (act == 11)
        {
            sleeve(20, 55, -1);
            sleeve(60, 55, 1);
        }

        if (act == 3)
        {
            for (int i = -1; i <= 1; i += 2)
            {
                int x = 40 + 19 * i + (int)Math.Round(2 * Math.Sin(t * Math.PI / 4));
                el(k, x - 5, 43, 11, 16);
                el(b, x - 4, 44, 9, 14);
                r(u, x - 2, 45, 2, 6);
                box(x - 4, 53, 9, 5, n);
                hand(x, 58 + beat);
            }
        }

        if (act == 4)
        {
            int y = 47 + beat + ((t % 16 >= 6 && t % 16 <= 11) ? 4 : 0);
            box(29, y, 22, 5, w);
            el(k, 29, y - 2, 22, 14);
            el(0xe15947, 30, y - 2, 20, 13);
            el(w, 29, y - 3, 22, 7);
            el(0xe89342, 31, y - 2, 18, 5);
            el(0xffe397, 32, y - 2, 7, 4);
            r(0x66af72, 45, y - 1, 3, 2);
            r(w, 34, y + 6, 12, 1);
            hand(28, y + 4);
            hand(54, y - 4);
            if (t % 16 >= 6 && t % 16 <= 11)
            {
                for (int j = 0; j < 16; j++)
                {
                    r(0x703d30, 40 + j, y - 2 - j / 4, 1, 1);
                    r(0x703d30, 40 + j, y - j / 4, 1, 1);
                }
            }

            if (t % 16 < 6 || t % 16 > 11)
                for (int i = 0; i < 18; i++)
                {
                    r(0x703d30, 40 + i, 39 + i / 6 + beat, 1, 1);
                    r(0x703d30, 40 + i, 41 + i / 6 + beat, 1, 1);
                }

            if (t % 16 < 6 || t % 16 > 11)
                for (int i = 0; i < 2; i++)
                    r(0xffcd56, 39 + 3 * i, 38 + q % 4, 2, 10 - q % 4);
        }

        if (act == 5)
        {
            int y = 42 + beat + ((t % 16 >= 6 && t % 16 <= 11) ? 3 : 0);
            box(39, y, 14, 18, 0xb04f77);
            r(0xffebc7, 40, y + 3, 12, 10);
            el(0xba4766, 43, y + 6, 6, 6);
            r(0x45945c, 46, y + 4, 4, 2);
            r(0x523647, 45, y - 5, 2, 6);
            r(0x523647, 40, y - 5, 6, 2);
            hand(38, y + 9);
            hand(53, y + 9);
        }

        if (act == 6)
        {
            for (int i = 0; i < 3; i++)
                if (i <= q / 3)
                    r(n, 64 + 5 * i, 12, 2, 2);
        }

        if (act == 7)
            phone();
        if (act == 8 && !quietSleep)
        {
            for (int i = 0; i < 2; i++)
            {
                int x = 61 + i * 8, y = 15 - i * 8 - beat;
                r(b, x, y, 6, 1);
                r(b, x, y + 5, 6, 1);
                for (int a = 1; a < 5; a++)
                    r(b, x + 5 - a, y + a, 1, 1);
            }
        }

        if (act == 9)
            laptop();
        if (act == 10)
        {
            for (int x = 14; x < 60; x += 44)
            {
                box(x - 3, 25 + beat, 8, 13, 0x949ec5);
                r(n, x, 28 + beat, 3, 7);
            }

            r(k, 71, 14 - beat, 2, 10);
            r(k, 71, 14 - beat, 5, 2);
            el(k, 67, 21 - beat, 6, 4);
        }

        if (act == 11)
        {
            box(24, 46, 32, 18, n);
            r(0x6ba9ce, 26, 48, 28, 12);
            poly(w, 38, 50, 38, 58, 45, 54);
            hand(23, 54);
            hand(57, 54);
        }
    }
}

class Clothes
{
    static int style = 2;
    static bool slim, sport, shirt;
    static Graphics g;
    const int k = 0x181521, h = 0x262331, j = 0x393342, l = 0x544a50, f = 0xffdbc4, s = 0xf3b695, d = 0xbe746b, n = 0x151c38, b = 0x303f6c, u = 0x414f78, w = 0xf5efe4, p = 0xf99891;
    static SolidBrush brush(int c)
    {
        return new SolidBrush(Color.FromArgb(c >> 16, c >> 8 & 255, c & 255));
    }

    static void r(int c, int x, int y, int a, int z)
    {
        using (var q = brush(c))
            g.FillRectangle(q, x, y, a, z);
    }

    static void poly(int c, params int[] v)
    {
        Point[] a = new Point[v.Length / 2];
        for (int i = 0; i < a.Length; i++)
            a[i] = new Point(v[i * 2], v[i * 2 + 1]);
        using (var q = brush(c))
            g.FillPolygon(q, a);
    }

    static void el(int c, int x, int y, int a, int z)
    {
        using (var q = brush(c))
            g.FillEllipse(q, x, y, a, z);
    }

    static void head(int m)
    {
        int jaw = m == 0 ? 34 : 36;
        var shape = g.Save();
        if (slim)
            g.ScaleTransform(.93f, 1);
        el(k, -18, 21, 36, 9);
        el(s, -17, 22, 34, 7);
        poly(k, -16, 12, 15, 12, 15, 27, 10, 32, slim ? 3 : 4, jaw + 1, slim ? -3 : -4, jaw + 1, -12, 32, -16, 27);
        poly(s, -15, 13, 14, 13, 14, 27, 9, 32, 4, jaw, -4, jaw, -11, 31, -15, 27);
        poly(f, -14, 14, 11, 14, 12, 27, 8, 32, 3, jaw, -4, jaw, -11, 31, -14, 27);
        if (m == 0)
            el(f, -15, 13, 29, 21);
        g.Restore(shape);
        for (int i = 0; i < 2; i++)
        {
            int x = i == 0 ? -11 : 4;
            if (style > 1)
            {
                int leftEye = i == 0 ? -11 : 5;
                int x0 = leftEye + (i == 0 ? 1 : 0);
                if (act == 8 || ((act == 0 || act == 6 || act == 9 || act == 10) && t == 23))
                {
                    r(k, x0 - 1, 25, 7, 1);
                    continue;
                }

                if (act == 2 || act == 3)
                {
                    r(k, x0 + 1, 24, 3, 3);
                    continue;
                }

                if (act == 0 && look != 0)
                {
                    r(0xfff5eb, x0 - 1, 24, 7, 3);
                    x0 += look;
                }

                bool brown = style == 3;
                r(brown ? 0x392320 : 0x201d20, x0, 23, 5, 4);
                r(brown ? 0x50302a : 0x302d30, x0 + 1, 27, 3, 1);
                r(brown ? 0x684034 : 0x363235, x0 + 1, 25, 3, 1);
                r(brown ? 0x956248 : 0x635c5b, x0 + 1, 26, 3, 1);
                r(0xfff9f1, x0 + 1, 24, 2, 1);
                r(0xffefe4, x0 + 3, 26, 1, 1);
                r(0x211b1d, x0 - 1, 23, 7, 1);
                r(0xffb2a5, i == 0 ? (slim ? -12 : -13) : (slim ? 6 : 7), 28, 5, 1);
                r(0xf29391, i == 0 ? (slim ? -11 : -12) : (slim ? 7 : 8), 28, 1, 2);
                r(0xf29391, i == 0 ? (slim ? -9 : -10) : (slim ? 9 : 10), 28, 1, 2);
                continue;
            }

            if (m == 0)
            {
                int dx = i == 0 ? -10 : 5;
                int size = 4;
                int left = dx + (i == 0 ? 4 - size : 0);
                r(k, left, 23, size, size + 1);
                r(0x84565a, left + 1, 23 + size, size - 2, 1);
                r(0xffffff, left + 1, 24, 1, 1);
                r(0xffb29e, i == 0 ? -12 : 6, 28, 4, 1);
            }
            else
            {
                int y = 23;
                r(0xbd806f, x - 1, y - 4, 6, 1);
                r(h, x, y - 4, 5, 1);
                r(w, x, y, 6, 3);
                r(k, x - 1, y, 7, 1);
                r(k, x + (i == 0 ? -1 : 5), y - 1, 2, 1);
                r(k, x + 1, y, 4, 3);
                r(0x87534b, x + 2, y + 2, 2, 1);
                r(w, x + 2, y + 1, 1, 1);
                r(s, x + 1, y + 3, 4, 1);
                if (m == 1)
                    r(0xffb29c, x - 1, 27, 5, 1);
            }
        }

        if (m != 0)
        {
            r(s, -2, 27, 1, 2);
            r(d, -2, 28, 2, 1);
        }

        if (style == 1)
            r(0x914e4a, -2, 30, 3, 1);
        else
            r(0xaa6564, -1, 31, 2, (act == 4 || act == 5) ? 2 : 1);
        if (m != 0)
            r(0xffa694, -2, 32, 3, 1);
        if (sport)
        {
            int a = shirt ? 0x36262b : 0x23202d, bg = shirt ? 0x493136 : 0x322d3c, hi = shirt ? 0x634348 : 0x484354, glint = shirt ? 0x956959 : 0x726778;
            r(0x000000, -10, 20, 5, 1);
            r(0x000000, 5, 20, 5, 1);
            if (!hat)
            {
                poly(k, -15, 27, -19, 22, -20, 15, -19, 9, -16, 5, -11, 1, -6, 0, -1, 2, 4, 0, 10, 1, 15, 4, 18, 8, 20, 16, 19, 20, 21, 22, 17, 22, 15, 27, 12, 20, 7, 15, 3, 12, -1, 12, -5, 15, -10, 17, -13, 22);
                poly(a, -17, 23, -19, 15, -17, 8, -11, 3, -6, 2, -1, 4, -3, 11, -9, 15, -13, 18, -15, 24, -15, 18);
                poly(a, 0, 4, 4, 1, 10, 2, 15, 6, 18, 11, 18, 17, 16, 15, 17, 21, 13, 18, 9, 14, 4, 11, 0, 10);
                poly(bg, -18, 17, -17, 10, -13, 5, -9, 3, -5, 3, -2, 5, -8, 6, -13, 11, -15, 18, -15, 13);
                poly(bg, -13, 15, -9, 9, -3, 6, -4, 9, -9, 13);
                poly(bg, 0, 6, 4, 2, 9, 3, 14, 6, 16, 11, 12, 8, 15, 14, 10, 9, 5, 7);
                poly(hi, -16, 11, -13, 6, -8, 4, -5, 4, -11, 7);
                poly(hi, 2, 5, 7, 3, 11, 5, 14, 8, 9, 6);
                r(glint, -12, 6, 2, 1);
                r(glint, 7, 4, 2, 1);
                poly(k, -1, 7, -1, 12, -3, 15, -8, 18, -5, 15, -4, 12);
                poly(a, -12, 15, -10, 14, -12, 19);
                r(k, -8, 15, 4, 1);
                r(k, -8, 16, 3, 1);
                poly(a, 1, 8, 5, 11, 11, 19, 6, 16, 2, 13);
                poly(k, 9, 14, 13, 17, 14, 23, 12, 20);
                poly(k, 12, 14, 16, 20, 20, 22, 16, 23, 15, 25);
                poly(a, -16, 15, -17, 22, -19, 23, -18, 19);
            }
        }
        else
        {
            const int dark = 0x211d29, mid = 0x352e39, lit = 0x51434a, gl = 0x7b6260;
            poly(k, -16, 25, -19, 19, -21, 18, -19, 15, -19, 10, -16, 6, -18, 6, -10, 2, -5, 1, -1, 2, 5, 0, 12, 2, 16, 6, 19, 8, 18, 9, 20, 14, 18, 13, 19, 20, 17, 19, 15, 27, 12, 19, 9, 15, 6, 13, 0, 12, -6, 13, -10, 17, -13, 24, -14, 27);
            poly(mid, -18, 18, -18, 11, -14, 7, -16, 7, -9, 3, -3, 3, -8, 6, -13, 14, -15, 20, -15, 14);
            poly(dark, -14, 16, -9, 6, -5, 4, 2, 3, -5, 10, -10, 19, -12, 21);
            poly(mid, -11, 14, -8, 7, -1, 2, 6, 1, 10, 3, 2, 4, -5, 8);
            poly(mid, 0, 10, 6, 4, 11, 3, 16, 7, 12, 6, 17, 12, 17, 17, 13, 12, 13, 16, 9, 10, 5, 9);
            poly(dark, 2, 8, 7, 6, 11, 7, 15, 15, 11, 12, 13, 20, 8, 14, 6, 11);
            poly(lit, -17, 12, -13, 6, -8, 4, -13, 8);
            poly(lit, -9, 10, -5, 5, 2, 2, -3, 6);
            poly(lit, 0, 8, 7, 3, 11, 4, 6, 5);
            poly(lit, 9, 6, 14, 8, 16, 13, 13, 10);
            r(gl, -14, 8, 2, 1);
            r(gl, -6, 7, 2, 1);
            r(gl, 4, 5, 2, 1);
            r(gl, 13, 9, 1, 1);
            r(0x000000, -10, 20, 5, 1);
            r(0x000000, 5, 20, 5, 1);
            poly(dark, -8, 11, -7, 16, -10, 21, -9, 16, -10, 13);
            poly(dark, -5, 10, -4, 16, -2, 19, -1, 20, -2, 16, -2, 10);
            poly(k, 5, 8, 7, 12, 5, 17, 2, 20, 0, 24, 0, 21, 3, 16, 4, 12);
            poly(mid, 3, 9, 2, 15, -1, 20, 0, 15, 0, 11);
            r(dark, 6, 12, 2, 4);
            poly(dark, -16, 16, -17, 21, -20, 23, -18, 19, -18, 16);
        }

        shape = g.Save();
        if (slim)
            g.ScaleTransform(.94f, 1);
        r(s, -16, 22, 2, 5);
        r(f, -17, 23, 2, 3);
        r(s, 14, 22, 2, 5);
        r(f, 15, 23, 2, 3);
        r(w, -16, 27, 1, 2);
        g.Restore(shape);
    }

    static int act = 0, t = 0, look = 0;
    const int snow = 0xfffcf6, ice = 0xd5dce9, sl = 0x9ca9c4, coal = 0x292631;
    static void knit()
    {
        const int gray = 0x474954, shade = 0x30323e, light = 0x60616d;
        poly(k, -22, 58, -21, 45, -19, 41, -15, 39, -7, 35, 7, 35, 15, 39, 19, 41, 21, 45, 22, 58);
        poly(gray, -21, 58, -20, 45, -18, 42, -14, 40, -7, 36, 7, 36, 14, 40, 18, 42, 20, 45, 21, 58);
        el(shade, -10, 31, 20, 12);
        el(0x222532, -9, 31, 18, 11);
        el(0xf3efe7, -8, 31, 16, 10);
        el(s, -7, 31, 14, 8);
        el(f, -5, 35, 10, 4);
        for (int i = -1; i <= 1; i += 2)
        {
            var z = g.Save();
            g.ScaleTransform(i, 1);
            for (int x = 1; x < 14; x += 3)
                for (int y = 45 + (x % 2); y < 58; y += 4)
                {
                    r(0x4e505b, x, y, 1, 2);
                    r(0x41434e, x + 1, y + 1, 1, 1);
                }

            r(0x555763, 17, 46, 1, 4);
            r(0x51535f, 19, 49, 1, 6);
            poly(light, 10, 38, 18, 42, 20, 46, 16, 43);
            poly(shade, 14, 58, 15, 46, 16, 52, 18, 51, 16, 54, 17, 58);
            poly(0x535560, 10, 41, 14, 45, 14, 49);
            r(0x565865, 0, 43, 3, 1);
            r(0x565865, 4, 42, 2, 1);
            r(0x565865, 7, 41, 1, 1);
            poly(k, 8, 28, 16, 24, 15, 31, 14, 34, 12, 36, 12, 34, 10, 37, 8, 36, 6, 31);
            poly(0x322b36, 11, 29, 15, 26, 14, 32, 13, 34, 13, 31, 10, 36, 10, 33);
            g.Restore(z);
        }
    }

    static void cap()
    {
        for (int i = -1; i <= 1; i += 2)
        {
            var z = g.Save();
            g.ScaleTransform(i, 1);
            poly(k, 9, 12, 18, 11, 18, 21, 15, 27, 14, 24, 13, 19);
            poly(0x312a34, 10, 13, 17, 13, 15, 23, 14, 19);
            g.Restore(z);
        }

        poly(k, -17, 15, -1, 10, 3, 12, -5, 17, -11, 20, -15, 24);
        poly(0x322b36, -16, 15, -2, 11, 1, 12, -6, 16, -12, 18, -15, 21);
        poly(0x554450, -14, 16, -4, 13, -9, 16, -14, 18);
        poly(k, -5, 12, 15, 12, 16, 23, 11, 20, 7, 16, 9, 19, 4, 17);
        poly(0x392e38, 0, 12, 14, 12, 15, 20, 10, 17, 5, 15, 6, 17);
        poly(0x54444e, 5, 13, 11, 14, 14, 18);
        poly(k, -19, 15, -22, 11, -22, 6, -20, 3, -15, 1, -9, 0, -5, -2, 4, -2, 10, 0, 16, 1, 20, 4, 21, 9, 19, 14, 16, 15, 0, 12);
        poly(0x292a35, -19, 14, -21, 10, -21, 6, -19, 4, -14, 2, -8, 1, -4, -1, 4, -1, 10, 1, 16, 2, 19, 5, 20, 9, 17, 13, 0, 10);
        poly(0x40414e, -20, 10, -20, 6, -17, 4, -9, 2, -5, 0, 3, 0, -5, 2, -9, 6, -8, 3, -14, 5, -17, 9, -17, 6);
        poly(0x1b1c26, -17, 12, -10, 8, 1, 6, 12, 6, 18, 5, 20, 9, 18, 12);
        poly(0x393a45, 5, 1, 13, 2, 18, 5, 12, 4);
        poly(k, -18, 14, -17, 11, -11, 9, -2, 8, 11, 8, 17, 10, 21, 13, 21, 15, 17, 16, 7, 13, -2, 13, -13, 16, -18, 16);
        poly(0x30313b, -17, 15, -16, 12, -10, 10, 0, 9, 11, 9, 17, 11, 20, 14, 17, 15, 8, 12, -2, 12, -12, 15);
        poly(0x535361, -16, 14, -12, 11, 0, 10, 8, 10, -4, 11);
    }

    static bool hat;
    static Bitmap glasses(Bitmap p, int offset)
    {
        var a = new Bitmap(160, 128);
        using (var h = Graphics.FromImage(a))
        {
            h.PixelOffsetMode = PixelOffsetMode.Half;
            h.InterpolationMode = InterpolationMode.NearestNeighbor;
            h.DrawImage(p, 0, 0, 160, 128);
            h.TranslateTransform(80, 12 + offset * 2);
            using (var pen = new Pen(Color.FromArgb(158, 148, 151), 1))
            {
                h.DrawLine(pen, -4, 48, 3, 48);
                for (int j = 0; j < 2; j++)
                {
                    var z = h.Save();
                    if (j == 1)
                    {
                        h.TranslateTransform(-1, 0);
                        h.ScaleTransform(-1, 1);
                    }

                    h.DrawPolygon(pen, new Point[] { new Point(3, 48), new Point(6, 44), new Point(24, 44), new Point(27, 47), new Point(26, 55), new Point(23, 58), new Point(7, 58), new Point(4, 55) });
                    h.DrawLine(Pens.Silver, 27, 47, 33, 46);
                    h.DrawLine(Pens.White, 19, 44, 23, 44);
                    h.DrawLine(Pens.White, 24, 48, 22, 51);
                    h.DrawLine(Pens.LightGray, 9, 58, 16, 58);
                    h.Restore(z);
                }
            }
        }

        p.Dispose();
        return a;
    }

    public static Bitmap dress(int m, int action, int phase, int dir)
    {
        slim = true;
        hat = m == 2;
        shirt = m == 3;
        sport = m == 1 || hat || shirt;
        act = action;
        t = phase;
        look = dir;
        Bitmap a = new Bitmap(80, 64);
        g = Graphics.FromImage(a);
        g.TranslateTransform(40, 6);
        g.PixelOffsetMode = PixelOffsetMode.Half;
        if (shirt)
        {
            const int gray = 0x95959f, cream = 0xfff5dd;
            poly(k, -21, 58, -21, 46, -19, 42, -16, 40, -7, 36, 7, 36, 16, 40, 19, 42, 21, 46, 21, 58);
            poly(gray, -20, 58, -20, 46, -18, 43, -15, 41, -7, 37, 7, 37, 15, 41, 18, 43, 20, 46, 20, 58);
            poly(s, -7, 33, 7, 33, 0, 44);
            poly(f, -5, 36, 5, 36, 0, 43);
            for (int i = -1; i <= 1; i += 2)
            {
                var z = g.Save();
                g.ScaleTransform(i, 1);
                poly(0x747482, 13, 58, 15, 46, 16, 52, 18, 49, 16, 55, 17, 58);
                poly(0x828290, 6, 36, 11, 41, 12, 49, 6, 45, 0, 50, 0, 44);
                poly(0x544f57, 5, 35, 9, 37, 10, 45, 5, 44, 0, 47, 0, 42);
                poly(0xd3c8b4, 6, 35, 8, 38, 9, 44, 5, 43, 0, 46, 0, 43);
                poly(cream, 6, 35, 8, 38, 9, 43, 5, 42, 1, 44);
                g.Restore(z);
            }

            r(0x797987, -1, 46, 3, 12);
            r(0xb4b2b8, 0, 46, 2, 12);
            for (int i = 48; i < 58; i += 6)
            {
                r(0x666673, 0, i, 2, 2);
                r(cream, 0, i, 1, 1);
            }
        }
        else if (hat)
            knit();
        else
        {
            int fabric = new int[]
            {
                0x707381,
                0x25315c,
                coal,
                snow
            }[m];
            int shadow = new int[]
            {
                0x484d61,
                0x171d3b,
                0x181720,
                ice
            }[m];
            int hi = new int[]
            {
                0xa2a5b1,
                0x405381,
                0x57525c,
                0xeaeefa
            }[m];
            poly(k, -24, 59, -23, 44, -20, 40, -8, 35, 0, 34, 8, 35, 20, 40, 23, 44, 24, 59);
            poly(fabric, -23, 59, -22, 44, -19, 41, -7, 36, 7, 36, 19, 41, 22, 44, 23, 59);
            for (int i = -1; i <= 1; i += 2)
            {
                var save = g.Save();
                g.ScaleTransform(i, 1);
                poly(shadow, 14, 58, 17, 45, 17, 51, 19, 58);
                poly(hi, 11, 38, 19, 41, 21, 45, 18, 42);
                if (m == 2)
                {
                    poly(hi, 18, 49, 21, 44, 20, 51);
                    r(shadow, 19, 55, 4, 1);
                }

                g.Restore(save);
            }

            poly(k, -7, 30, 7, 30, 7, 39, 0, 47, -7, 39);
            poly(s, -6, 31, 6, 31, 6, 38, 0, 45, -6, 38);
            poly(f, -5, 36, 5, 36, 5, 38, 0, 43, -5, 38);
            if (m == 0)
            {
                poly(ice, -8, 35, 0, 40, 8, 35, 4, 52, 0, 58, -5, 50);
                poly(n, -3, 39, 3, 39, 2, 43, 4, 56, -4, 56, -2, 43);
                r(b, -2, 40, 4, 2);
                r(0x455885, -1, 44, 3, 10);
                for (int y = 45; y < 56; y += 5)
                {
                    for (int x = -2; x <= 2; x++)
                    {
                        r(0xb34356, x, y + (x + 2) / 2, 1, 1);
                        r(0xb3c7de, x, y + 1 + (x + 2) / 2, 1, 1);
                    }
                }

                for (int i = -1; i <= 1; i += 2)
                {
                    var save = g.Save();
                    g.ScaleTransform(i, 1);
                    poly(snow, 0, 39, 6, 35, 8, 37, 5, 44);
                    poly(0x3b4055, 7, 34, 13, 39, 11, 42, 14, 44, 2, 58, 0, 58, 5, 44);
                    poly(0x898d99, 8, 35, 12, 39, 9, 42, 12, 44, 1, 57, 5, 46);
                    poly(hi, 8, 36, 9, 38, 5, 47);
                    g.Restore(save);
                }

                r(shadow, 9, 51, 6, 2);
                r(hi, 9, 53, 6, 1);
            }

            if (m == 1)
            {
                r(snow, -15, 45, 30, 10);
                r(0x871e39, -15, 46, 30, 8);
                r(0x611934, -15, 52, 30, 2);
                poly(snow, -7, 37, 0, 40, 7, 37, 1, 46, -1, 46);
                for (int i = -1; i <= 1; i += 2)
                {
                    var save = g.Save();
                    g.ScaleTransform(i, 1);
                    poly(k, 6, 35, 14, 32, 13, 40, 1, 47, 4, 39);
                    poly(0x394673, 7, 36, 13, 33, 12, 39, 2, 45);
                    poly(n, 7, 37, 11, 36, 3, 43);
                    r(hi, 18, 46, 1, 12);
                    g.Restore(save);
                }

                r(k, -1, 45, 2, 14);
                r(0x485577, 0, 48, 1, 10);
                r(sl, -1, 45, 1, 3);
                r(snow, -1, 45, 1, 1);
            }

            if (m == 2)
            {
                poly(ice, -8, 36, -2, 40, 7, 36, 8, 58, -8, 58);
                poly(snow, -6, 37, 0, 40, 5, 37, 4, 58, -5, 58);
                for (int i = -1; i <= 1; i += 2)
                {
                    var save = g.Save();
                    g.ScaleTransform(i, 1);
                    poly(k, 6, 34, 14, 32, 13, 40, 16, 43, 6, 55, 5, 58, 3, 58);
                    poly(0x423d47, 7, 35, 13, 33, 12, 41, 14, 43, 5, 53);
                    poly(coal, 8, 37, 12, 35, 11, 41, 14, 43, 6, 50);
                    poly(hi, 7, 38, 12, 41, 8, 40);
                    r(sl, 10, 43, 1, 1);
                    r(hi, 5, 53, 1, 5);
                    g.Restore(save);
                }

                r(hi, 9, 50, 6, 1);
                r(ice, 13, 50, 2, 1);
                r(sl, 0, 45, 1, 1);
                r(sl, 0, 52, 1, 1);
            }

            if (m == 3)
            {
                poly(s, -7, 35, 6, 35, 0, 44);
                poly(snow, -4, 41, 0, 45, 4, 41, 3, 46, -3, 46);
                for (int i = -1; i <= 1; i += 2)
                {
                    var save = g.Save();
                    g.ScaleTransform(i, 1);
                    poly(sl, 6, 34, 11, 41, 9, 46, 2, 41);
                    poly(snow, 6, 34, 10, 40, 9, 44, 2, 40);
                    poly(ice, 13, 44, 16, 48, 13, 47);
                    g.Restore(save);
                }

                r(ice, -1, 45, 1, 13);
                r(sl, 0, 47, 1, 1);
                r(sl, 0, 54, 1, 1);
                r(ice, 6, 49, 7, 1);
                r(ice, 12, 50, 1, 5);
            }
        }

        int offset = (act == 8 || act == 7 || act == 9 || (act == 10 && t % 8 < 4)) ? 1 : 0;
        g.TranslateTransform(0, offset);
        if (!hat)
            poly(k, -16, 24, -14, 32, -15, 35, -12, 33, -11, 36, -8, 32, 9, 32, 13, 35, 13, 32, 16, 33, 14, 28, 15, 22);
        head(0);
        if (shirt)
        {
            poly(0x36262b, -14, 28, -13, 33, -11, 31, -11, 34, -9, 31);
            poly(0x36262b, 11, 29, 14, 28, 14, 32, 12, 31, 12, 34);
            {
                poly(0x36262b, -6, 9, 6, 8, 10, 14, 11, 19, 5, 14, 1, 13, -5, 17, -9, 20, -7, 16, -13, 19);
                poly(0x493136, -4, 7, 2, 9, -3, 14, -7, 16);
                poly(0x291e28, -4, 12, -3, 16, -5, 22, -5, 18);
                poly(0x483136, -1, 10, 2, 11, 1, 15, -2, 19, 0, 14);
                poly(0x291e28, 4, 12, 7, 15, 8, 22, 6, 18);
                poly(0x614147, 9, 14, 11, 17, 12, 21);
            }
        }

        if (hat)
        {
            r(f, 4, 33, 1, 1);
            cap();
        }

        mood();
        if (shirt)
        {
            r(f, -12, 28, 5, 2);
            r(f, 6, 28, 5, 2);
            r(0x64b7a6, -11, 28, 2, 2);
            r(0x9ddaca, -11, 28, 1, 1);
        }

        g.ResetTransform();
        if (hat)
        {
            g.Dispose();
            a = glasses(a, offset);
            g = Graphics.FromImage(a);
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.ScaleTransform(2, 2);
        }

        prop();
        g.Dispose();
        return a;
    }

    static void box(int x, int y, int width, int height, int col)
    {
        r(k, x + 1, y, width - 2, height);
        r(k, x, y + 1, width, height - 2);
        r(col, x + 1, y + 1, width - 2, height - 2);
    }

    static void hand(int x, int y)
    {
        el(k, x - 4, y - 3, 9, 8);
        el(s, x - 3, y - 2, 7, 6);
        el(f, x - 3, y - 2, 7, 5);
    }

    static void star(int x, int y, int c)
    {
        r(c, x - 2, y, 5, 1);
        r(c, x, y - 2, 1, 5);
        r(w, x, y, 1, 1);
    }

    static void sleeve(int x, int y, int side)
    {
        int end = 40 + side * 17;
        for (int pass = 0; pass < 2; pass++)
            for (int j = 0; j <= 16; j++)
            {
                int cx = x + (end - x) * j / 16, cy = y + (61 - y) * j / 16;
                if (pass == 0)
                    el(k, cx - 6, cy - 6, 13, 13);
                else
                    el(shirt ? 0x95959f : hat ? 0x474954 : sport ? 0x25315c : 0x707381, cx - 5, cy - 5, 11, 11);
            }

        el(shirt ? 0x797987 : hat ? 0x30323e : sport ? 0x171d3b : 0x484d61, x - 5, y - 4, 11, 10);
    }

    static void mood()
    {
        bool happy = act == 1, tasty = (act == 4 || act == 5) && t % 16 >= 6 && t % 16 <= 11;
        if (tasty)
        {
            int bite = t % 16;
            bool peak = bite >= 7 && bite <= 10;
            for (int i = -1; i <= 1; i += 2)
            {
                var save = g.Save();
                g.ScaleTransform(i, 1);
                r(f, 3, 20, 9, 10);
                r(0, 7, 20, 4, 1);
                r(0, 4, peak ? 21 : 20, 3, 1);
                if (peak)
                {
                    r(0, 3, 22, 2, 1);
                    if (bite == 8 || bite == 9)
                        r(0, 2, 23, 2, 1);
                    r(k, 8, 24, 2, 1);
                    r(k, 5, 25, 3, 1);
                    r(k, 4, 26, 6, 1);
                }
                else
                {
                    r(k, 4, 24, 7, 1);
                    r(0x362a2b, 5, 25, 5, 2);
                    r(0x786063, 6, 26, 3, 1);
                    r(w, 6, 25, 1, 1);
                }

                r(0xffaf9f, 7, 28, 5, 1);
                r(0xf89991, 8, 28, 1, 2);
                r(0xf89991, 10, 28, 1, 2);
                g.Restore(save);
            }

            r(f, -4, 30, 8, 3);
            r(0x94484c, -2, 30, 4, 1);
            r(0x94484c, 2, 29, 1, 1);
            r(0x94484c, -3, 29, 1, 1);
            return;
        }

        if (act == 6)
        {
            r(f, -3, 30, 6, 3);
            r(0xa76160, -1, 31, 2, 1);
            for (int x = -8; x <= 7; x += 15)
            {
                r(f, x - 3, 23, 7, 7);
                if (t == 11 || t == 12)
                {
                    r(k, x - 2, 25, 5, 1);
                    continue;
                }

                int dx = t < 7 || t > 25 ? 0 : 1;
                r(0xfff1de, x - 3, 25, 7, 2);
                r(k, x - 3, 24, 7, 1);
                r(0x302833, x - 2 + dx, 25, 4, 3);
                r(0x66545a, x - 2 + dx, 27, 4, 1);
                r(w, x - 2 + dx, 25, 1, 1);
                r(0xffbaa9, x - 2, 28, 4, 1);
            }

            return;
        }

        if (!happy)
            return;
        bool smiling = t >= 4 && t <= 12;
        for (int i = -1; i <= 1; i += 2)
        {
            var save = g.Save();
            g.ScaleTransform(i, 1);
            r(f, 3, 23, 9, 7);
            if (!smiling)
            {
                r(k, 4, 24, 7, 1);
                r(0x362a2b, 5, 25, 5, 2);
                r(0x786063, 6, 26, 3, 1);
                r(w, 6, 25, 1, 1);
            }
            else
            {
                r(f, 4, 20, 7, 1);
                r(0, 5, 20, 5, 1);
                r(0, 10, 21, 1, 1);
                r(k, 5, 25, 6, 1);
                r(k, 10, 26, 2, 1);
                r(k, 4, 26, 1, 1);
            }

            r(0xffb1a0, 7, 28, 5, 1);
            r(0xff988a, 9, 28, 1, 1);
            g.Restore(save);
        }

        r(f, -4, 29, 8, 4);
        int lip = 0x91494a;
        if (!smiling)
        {
            r(lip, -1, 31, 3, 1);
            r(lip, 2, 30, 1, 1);
        }
        else
        {
            r(lip, -2, 31, 4, 1);
            r(lip, -3, 30, 1, 1);
            r(lip, 2, 30, 2, 1);
        }
    }

    static void phone()
    {
        const int silver = 0xcbd1dc;
        box(32, 40, 16, 21, silver);
        r(0xf4f6ff, 33, 41, 14, 1);
        r(0x939ead, 46, 42, 1, 17);
        box(33, 41, 7, 7, 0xa3adbf);
        el(k, 34, 42, 3, 3);
        el(k, 37, 44, 2, 2);
        r(k, 34, 46, 2, 1);
        r(w, 38, 42, 1, 1);
        r(0xa4afbf, 37, 52, 6, 3);
        r(0xa4afbf, 38, 55, 4, 1);
        r(0xffffff, 40, 49, 2, 1);
        r(0xffffff, 41, 48, 2, 1);
        r(0xffffff, 37, 51, 6, 3);
        r(0xffffff, 38, 50, 2, 1);
        r(0xffffff, 41, 50, 2, 1);
        r(0xffffff, 38, 54, 4, 1);
        hand(31, 52);
        hand(49, 52);
    }

    static void pass(int x, int y, int a, int col, int ink)
    {
        var st = g.Save();
        g.TranslateTransform(x, y);
        g.RotateTransform(a);
        r(0x99a1b1, -9, -4, 19, 10);
        r(col, -9, -4, 18, 9);
        r(ink, -9, -4, 18, 1);
        r(0x777885, -8, -2, 6, 1);
        r(0xa3a4aa, -8, 0, 4, 1);
        r(0x777885, -8, 2, 5, 1);
        for (int z = 0; z < 4; z++)
            r(0x3c404d, 1 + 2 * z, -1, 1, 4);
        g.Restore(st);
    }

    static void laptop()
    {
        box(20, 46, 40, 17, 0xa4aaba);
        r(0xeaf0f8, 21, 47, 38, 14);
        pass(31, 53, -13, 0xfff9ee, 0x8a98af);
        pass(49, 53, 12, 0xfffdf7, 0xab6b62);
        pass(40, 56, -6, 0xfffefa, 0x52698c);
        r(0xfffefa, 32, 53, 8, 6);
        r(0x405985, 32, 56, 8, 1);
        r(0x405985, 32, 55, 1, 1);
        r(0x405985, 36, 55, 2, 1);
        r(0x405985, 35, 54, 2, 1);
        r(0x405985, 34, 53, 2, 1);
        r(0x405985, 36, 57, 2, 1);
        r(0x405985, 35, 58, 2, 1);
        box(18, 61, 44, 3, 0xd8dfe8);
    }

    static void prop()
    {
        int q = t % 8, beat = q < 4 ? 0 : 1;
        if (act == 4)
        {
            sleeve(26, 52 + beat, -1);
            sleeve(56, 46 + beat + ((t % 16 >= 6 && t % 16 <= 11) ? 4 : 0), 1);
        }

        if (act == 5)
        {
            sleeve(35, 53 + beat, -1);
            sleeve(55, 53 + beat, 1);
        }

        if (act == 7)
        {
            sleeve(29, 53, -1);
            sleeve(51, 52 + beat, 1);
        }

        if (act == 11)
        {
            sleeve(20, 55, -1);
            sleeve(60, 55, 1);
        }

        if (act == 3)
        {
            for (int i = -1; i <= 1; i += 2)
            {
                int x = 40 + 19 * i + (int)Math.Round(2 * Math.Sin(t * Math.PI / 4));
                el(k, x - 5, 43, 11, 16);
                el(b, x - 4, 44, 9, 14);
                r(u, x - 2, 45, 2, 6);
                box(x - 4, 53, 9, 5, n);
                hand(x, 58 + beat);
            }
        }

        if (act == 4)
        {
            int y = 47 + beat + ((t % 16 >= 6 && t % 16 <= 11) ? 4 : 0);
            box(29, y, 22, 5, w);
            el(k, 29, y - 2, 22, 14);
            el(0xe15947, 30, y - 2, 20, 13);
            el(w, 29, y - 3, 22, 7);
            el(0xe89342, 31, y - 2, 18, 5);
            el(0xffe397, 32, y - 2, 7, 4);
            r(0x66af72, 45, y - 1, 3, 2);
            r(w, 34, y + 6, 12, 1);
            hand(28, y + 4);
            hand(54, y - 4);
            if (t % 16 >= 6 && t % 16 <= 11)
            {
                for (int j = 0; j < 16; j++)
                {
                    r(0x703d30, 40 + j, y - 2 - j / 4, 1, 1);
                    r(0x703d30, 40 + j, y - j / 4, 1, 1);
                }
            }

            if (t % 16 < 6 || t % 16 > 11)
                for (int i = 0; i < 18; i++)
                {
                    r(0x703d30, 40 + i, 39 + i / 6 + beat, 1, 1);
                    r(0x703d30, 40 + i, 41 + i / 6 + beat, 1, 1);
                }

            if (t % 16 < 6 || t % 16 > 11)
                for (int i = 0; i < 2; i++)
                    r(0xffcd56, 39 + 3 * i, 38 + q % 4, 2, 10 - q % 4);
        }

        if (act == 5)
        {
            int y = 42 + beat + ((t % 16 >= 6 && t % 16 <= 11) ? 3 : 0);
            box(39, y, 14, 18, 0xb04f77);
            r(0xffebc7, 40, y + 3, 12, 10);
            el(0xba4766, 43, y + 6, 6, 6);
            r(0x45945c, 46, y + 4, 4, 2);
            r(0x523647, 45, y - 5, 2, 6);
            r(0x523647, 40, y - 5, 6, 2);
            hand(38, y + 9);
            hand(53, y + 9);
        }

        if (act == 6)
        {
            for (int i = 0; i < 3; i++)
                if (i <= q / 3)
                    r(n, 64 + 5 * i, 12, 2, 2);
        }

        if (act == 7)
            phone();
        if (act == 8)
        {
            for (int i = 0; i < 2; i++)
            {
                int x = 61 + i * 8, y = 15 - i * 8 - beat;
                r(b, x, y, 6, 1);
                r(b, x, y + 5, 6, 1);
                for (int a = 1; a < 5; a++)
                    r(b, x + 5 - a, y + a, 1, 1);
            }
        }

        if (act == 9)
            laptop();
        if (act == 10)
        {
            for (int x = 19; x < 62; x += 38)
            {
                box(x - 3, 25 + beat, 8, 13, 0x949ec5);
                r(n, x, 28 + beat, 3, 7);
            }

            r(k, 71, 14 - beat, 2, 10);
            r(k, 71, 14 - beat, 5, 2);
            el(k, 67, 21 - beat, 6, 4);
        }

        if (act == 11)
        {
            box(24, 46, 32, 18, n);
            r(0x6ba9ce, 26, 48, 28, 12);
            poly(w, 38, 50, 38, 58, 45, 54);
            hand(23, 54);
            hand(57, 54);
        }
    }
}

class Lift
{
    static int style = 2;
    static Graphics g;
    const int k = 0x181521, h = 0x262331, j = 0x393342, l = 0x544a50, f = 0xffdbc4, s = 0xf3b695, d = 0xbe746b, n = 0x151c38, b = 0x303f6c, u = 0x414f78, w = 0xf5efe4, p = 0xf99891;
    static SolidBrush brush(int c)
    {
        return new SolidBrush(Color.FromArgb(c >> 16, c >> 8 & 255, c & 255));
    }

    static void r(int c, int x, int y, int a, int z)
    {
        using (var q = brush(c))
            g.FillRectangle(q, x, y, a, z);
    }

    static void poly(int c, params int[] v)
    {
        Point[] a = new Point[v.Length / 2];
        for (int i = 0; i < a.Length; i++)
            a[i] = new Point(v[i * 2], v[i * 2 + 1]);
        using (var q = brush(c))
            g.FillPolygon(q, a);
    }

    static void el(int c, int x, int y, int a, int z)
    {
        using (var q = brush(c))
            g.FillEllipse(q, x, y, a, z);
    }

    static void head(int m)
    {
        int jaw = m == 0 ? 34 : 36;
        poly(k, -17, 19, -18, 32, -13, 30, -15, 36, -6, 33, 8, 34, 16, 37, 14, 31, 19, 32, 16, 21);
        el(k, -20, 2, 40, 29);
        el(k, -17, 9, 34, 23);
        el(k, -18, 21, 36, 9);
        el(s, -17, 22, 34, 7);
        poly(k, -16, 12, 15, 12, 15, 27, 10, 32, 4, jaw + 1, -4, jaw + 1, -12, 32, -16, 27);
        poly(s, -15, 13, 14, 13, 14, 27, 9, 32, 4, jaw, -4, jaw, -11, 31, -15, 27);
        poly(f, -14, 14, 11, 14, 12, 27, 8, 32, 3, jaw, -4, jaw, -11, 31, -14, 27);
        if (m == 0)
            el(f, -15, 13, 29, 21);
        for (int i = 0; i < 2; i++)
        {
            int x = i == 0 ? -11 : 4;
            if (style > 1)
            {
                int leftEye = i == 0 ? -11 : 5;
                int x0 = leftEye + (i == 0 ? 1 : 0);
                if (act == 8 || ((act == 0 || act == 6 || act == 9 || act == 10) && t == 23))
                {
                    r(k, x0 - 1, 25, 7, 1);
                    continue;
                }

                if (act == 2 || act == 3)
                {
                    r(k, x0 + 1, 24, 3, 3);
                    continue;
                }

                if (act == 12)
                {
                    var eye = g.Save();
                    g.ResetTransform();
                    g.TranslateTransform(i == 0 ? 29 : 43, i == 0 ? 52 : 49);
                    g.TranslateTransform(-x0 - 2, -25);
                    el(k, x0, 22, 5, 6);
                    r(0x695049, x0 + 1, 26, 3, 1);
                    r(w, x0 + 1, 23, 2, 2);
                    g.Restore(eye);
                    r(0xffac9c, i == 0 ? -12 : 7, 28, 5, 1);
                    continue;
                }

                if (act == 0 && look != 0)
                {
                    r(0xfff5eb, x0 - 1, 24, 7, 3);
                    x0 += look;
                }

                bool brown = style == 3;
                r(brown ? 0x392320 : 0x201d20, x0, 23, 5, 4);
                r(brown ? 0x50302a : 0x302d30, x0 + 1, 27, 3, 1);
                r(brown ? 0x684034 : 0x363235, x0 + 1, 25, 3, 1);
                r(brown ? 0x956248 : 0x635c5b, x0 + 1, 26, 3, 1);
                r(0xfff9f1, x0 + 1, 24, 2, 1);
                r(0xffefe4, x0 + 3, 26, 1, 1);
                r(0x211b1d, x0 - 1, 23, 7, 1);
                r(0xffb2a5, i == 0 ? -13 : 7, 28, 5, 1);
                r(0xf29391, i == 0 ? -12 : 8, 28, 1, 2);
                r(0xf29391, i == 0 ? -10 : 10, 28, 1, 2);
                continue;
            }

            if (m == 0)
            {
                int dx = i == 0 ? -10 : 5;
                int size = 4;
                int left = dx + (i == 0 ? 4 - size : 0);
                r(k, left, 23, size, size + 1);
                r(0x84565a, left + 1, 23 + size, size - 2, 1);
                r(0xffffff, left + 1, 24, 1, 1);
                r(0xffb29e, i == 0 ? -12 : 6, 28, 4, 1);
            }
            else
            {
                int y = 23;
                r(0xbd806f, x - 1, y - 4, 6, 1);
                r(h, x, y - 4, 5, 1);
                r(w, x, y, 6, 3);
                r(k, x - 1, y, 7, 1);
                r(k, x + (i == 0 ? -1 : 5), y - 1, 2, 1);
                r(k, x + 1, y, 4, 3);
                r(0x87534b, x + 2, y + 2, 2, 1);
                r(w, x + 2, y + 1, 1, 1);
                r(s, x + 1, y + 3, 4, 1);
                if (m == 1)
                    r(0xffb29c, x - 1, 27, 5, 1);
            }
        }

        if (m != 0)
        {
            r(s, -2, 27, 1, 2);
            r(d, -2, 28, 2, 1);
        }

        if (act == 12)
        {
            el(0x763538, -3, 28, 5, 5);
            r(0xfa9587, -2, 30, 3, 2);
            r(0x548da5, 11, 27, 2, 3);
            r(0xa5ecf1, 11, 28, 1, 1);
        }
        else if (style == 1)
            r(0x914e4a, -2, 30, 3, 1);
        else
            r(0xaa6564, -1, 31, 2, (act == 4 || act == 5) ? 2 : 1);
        if (m != 0)
            r(0xffa694, -2, 32, 3, 1);
        if (act != 1)
        {
            r(0, -10, 20, 5, 1);
            r(0, 5, 20, 5, 1);
        } // loose curtain fringe

        poly(k, -19, 25, -21, 16, -19, 9, -16, 6, -12, 3, -5, 1, 0, 2, 5, 1, 12, 3, 18, 8, 20, 18, 17, 27, 14, 29, 13, 21, 10, 17, 12, 23, 7, 20, 1, 13, -1, 11, -3, 17, -9, 22, -7, 17, -13, 22, -14, 28);
        poly(h, -19, 21, -19, 12, -15, 7, -9, 3, -2, 3, 0, 6, -4, 12, -7, 17, -13, 20, -10, 16, -16, 19, -17, 24);
        poly(h, 0, 6, 4, 2, 12, 4, 17, 9, 19, 16, 16, 23, 14, 17, 10, 14, 9, 18, 5, 15, 2, 11);
        poly(j, -18, 15, -15, 8, -8, 4, -2, 5, -7, 7, -13, 14, -11, 10);
        poly(j, 1, 6, 5, 3, 12, 5, 16, 10, 10, 7, 13, 12, 6, 8);
        poly(j, -11, 16, -6, 9, -2, 7, -5, 13);
        poly(k, -5, 8, -4, 13, -3, 14, -2, 10);
        poly(h, 6, 9, 4, 15, 2, 17, 2, 11);
        poly(k, -17, 14, -21, 21, -18, 20, -22, 25, -15, 22);
        poly(h, 14, 12, 22, 20, 19, 20, 22, 24, 16, 22);
        poly(k, -17, 12, -15, 5, -8, 1, 1, 3, -10, 4);
        poly(j, 4, 3, 12, 2, 18, 8, 12, 5);
        r(l, -14, 9, 3, 1);
        r(l, -11, 7, 4, 1);
        r(l, 6, 6, 4, 1);
        r(l, 10, 7, 2, 1);
        if (m != 0)
        {
            poly(k, -19, 17, -22, 22, -19, 20, -18, 24);
            poly(k, 12, 7, 16, 6, 19, 9, 16, 8, 18, 12);
            r(w, 15, 27, 1, 2);
        }
    }

    static int act = 12, t = 0, look = 0;
    static void leg(int x, int y, int angle)
    {
        var st = g.Save();
        g.TranslateTransform(x, y);
        g.RotateTransform(angle);
        g.TranslateTransform(0, 16);
        g.RotateTransform(-24);
        g.TranslateTransform(0, -16);
        poly(k, -5, 12, 5, 12, 5, 19, 2, 23, -4, 24, -8, 23, -9, 20, -5, 17);
        poly(w, -4, 15, 4, 15, 4, 19, 1, 22, -5, 23, -8, 22, -7, 20, -4, 18);
        poly(0x8595bc, -7, 20, -3, 18, 4, 17, 4, 19, -1, 20, -4, 22);
        r(b, -3, 18, 4, 1);
        g.TranslateTransform(0, 16);
        g.RotateTransform(24);
        g.TranslateTransform(0, -16);
        poly(k, -8, -6, 8, -6, 8, 6, 6, 14, 4, 17, -5, 17, -7, 14, -8, 6);
        poly(h, -7, -5, 7, -5, 7, 6, 5, 14, 3, 16, -4, 16, -6, 13);
        poly(j, -6, 2, -3, 5, -4, 11, -1, 13, -5, 12);
        poly(k, 6, 6, 2, 10, 5, 9, 4, 13);
        r(k, -5, 15, 9, 2);
        g.Restore(st);
    }

    static void far()
    {
        poly(k, 24, 58, 33, 59, 31, 70, 29, 78, 18, 76, 19, 69, 21, 62);
        poly(b, 24, 59, 32, 59, 30, 69, 28, 77, 19, 75, 20, 69, 22, 62);
        poly(n, 28, 70, 31, 64, 30, 74, 28, 78, 19, 75, 19, 72);
        poly(w, 21, 65, 30, 68, 29, 72, 20, 69);
        poly(k, 18, 73, 24, 73, 31, 76, 30, 80, 25, 78, 18, 77);
        poly(b, 19, 74, 24, 74, 30, 77, 29, 78, 19, 76);
        poly(k, 19, 77, 27, 78, 26, 82, 24, 84, 21, 83, 19, 81);
        poly(s, 20, 77, 26, 78, 26, 81, 24, 83, 21, 82, 20, 80);
        poly(f, 20, 78, 25, 79, 25, 82, 21, 81);
    }

    static void near()
    {
        // fabric at the back of the shoulder
        poly(n, 52, 54, 62, 47, 66, 49, 65, 58, 55, 73, 48, 74, 44, 70);
        poly(k, 50, 52, 56, 48, 61, 48, 64, 51, 64, 56, 59, 64, 56, 69, 52, 75, 41, 72, 42, 67, 46, 59);
        poly(b, 51, 53, 56, 49, 61, 49, 63, 51, 63, 56, 58, 64, 55, 69, 51, 74, 42, 71, 43, 67, 47, 59);
        poly(u, 50, 56, 54, 51, 59, 50, 61, 52, 56, 52);
        poly(n, 62, 54, 62, 57, 58, 62, 54, 64);
        poly(w, 47, 58, 52, 58, 60, 62, 58, 65, 51, 62, 45, 62);
        poly(n, 57, 65, 53, 70, 48, 71, 52, 68);
        poly(u, 45, 63, 47, 63, 43, 68);
        poly(k, 41, 69, 47, 69, 54, 72, 52, 76, 46, 74, 41, 74);
        poly(b, 42, 70, 47, 70, 53, 73, 52, 74, 46, 72, 42, 72);
        poly(k, 43, 73, 50, 73, 50, 78, 48, 81, 44, 81, 42, 79);
        poly(s, 44, 73, 49, 74, 49, 78, 47, 80, 44, 80, 43, 78);
        poly(f, 44, 75, 48, 75, 48, 78, 46, 80, 44, 79, 43, 78);
        r(d, 47, 78, 1, 1);
    }

    public static Bitmap paint(bool hand)
    {
        Bitmap a = new Bitmap(96, 108);
        g = Graphics.FromImage(a);
        g.PixelOffsetMode = PixelOffsetMode.Half;
        if (!hand)
        {
            g.TranslateTransform(5, 8);
            g.ScaleTransform(.89f, .90f);
            leg(43, 77, 5);
            leg(60, 74, -4);
            g.ResetTransform();
            g.TranslateTransform(6, 11);
            g.ScaleTransform(.84f, .81f);
            far();
            g.ResetTransform();
            poly(k, 31, 54, 57, 18, 64, 17, 65, 45, 66, 61, 67, 74, 60, 78, 43, 82, 33, 80);
            poly(b, 32, 54, 58, 19, 63, 18, 64, 45, 65, 61, 66, 73, 59, 77, 43, 81, 34, 79);
            poly(u, 61, 20, 63, 20, 64, 43, 62, 39);
            poly(n, 60, 22, 62, 37, 65, 59, 61, 66, 58, 62);
            g.TranslateTransform(6, 11);
            g.ScaleTransform(.84f, .81f);
            poly(n, 32, 62, 42, 68, 44, 79, 62, 73, 71, 64, 71, 78, 54, 85, 34, 86);
            poly(w, 32, 64, 70, 55, 71, 65, 33, 74);
            poly(0xb72b44, 33, 74, 71, 65, 72, 78, 64, 82, 45, 87, 33, 85);
            poly(0x821f3d, 33, 82, 45, 84, 61, 80, 72, 75, 72, 78, 64, 82, 45, 87, 33, 85);
            r(0xc63451, 38, 65, 6, 2);
            r(n, 38, 68, 6, 2);
            r(n, 46, 64, 2, 5);
            r(n, 49, 63, 1, 5);
            poly(n, 33, 62, 36, 63, 35, 70, 33, 75);
            poly(n, 50, 56, 53, 59, 51, 67);
            near();
            g.ResetTransform();
            var save = g.Save();
            g.TranslateTransform(35, 43);
            g.RotateTransform(-11);
            g.ScaleTransform(.93f, .93f);
            g.TranslateTransform(0, -17);
            el(k, -25, -5, 50, 44);
            el(b, -24, -4, 48, 42);
            el(0x475986, -22, -4, 44, 39);
            el(b, -23, -2, 46, 40);
            el(n, -22, 0, 44, 37);
            head(0);
            g.Restore(save);
        }
        else
        {
            const int ink = 0x573747, skin = 0xffe1ce;
            poly(ink, 48, 14, 50, 7, 57, 1, 74, 1, 72, 13, 69, 17, 63, 22, 60, 22, 59, 19, 62, 14, 63, 9, 59, 9, 55, 14, 57, 19, 54, 21);
            poly(skin, 50, 14, 52, 7, 58, 2, 73, 2, 71, 12, 68, 16, 62, 21, 60, 20, 63, 14, 65, 8, 58, 8, 54, 14, 56, 19, 54, 19);
            poly(0xf5b89f, 60, 20, 63, 15, 62, 20);
            poly(k, 51, 26, 54, 19, 59, 16, 61, 22, 58, 23);
            poly(0x495d94, 52, 25, 55, 20, 59, 18, 60, 22, 57, 23);
            r(0xffc04d, 9, 24, 2, 6);
            r(0xffc04d, 7, 26, 6, 2);
            r(0xffc04d, 14, 21, 2, 2);
        }

        g.Dispose();
        return a;
    }
}

class Scenes
{
    static Graphics g;
    const int k = 0x1b1827, w = 0xfffaf0, f = 0xffdbc4, s = 0xf3b695, red = 0xdb4857, gold = 0xffcf64, blue = 0x55569b;
    static void r(int c, int x, int y, int a, int b)
    {
        using (var br = new SolidBrush(Color.FromArgb(c | unchecked((int)0xff000000))))
            g.FillRectangle(br, x, y, a, b);
    }

    static void box(int c, int x, int y, int a, int b)
    {
        r(c, x + 1, y, a - 2, b);
        r(c, x, y + 1, a, b - 2);
    }

    static void star(int x, int y, int c)
    {
        r(c, x - 2, y, 5, 1);
        r(c, x, y - 2, 1, 5);
        r(w, x, y, 1, 1);
    }

    static void hand(int x, int y)
    {
        box(k, x - 4, y - 3, 9, 8);
        box(s, x - 3, y - 2, 7, 6);
        box(f, x - 3, y - 2, 7, 5);
    }

    static void book(int t)
    {
        for (int j = -1; j <= 1; j += 2)
        {
            var z = g.Save();
            g.TranslateTransform(40, 0);
            g.ScaleTransform(j, 1);
            for (int x = 0; x < 18; x++)
            {
                int y = 45 - (x + 1) / 5;
                r(k, x, y, 1, 18);
                r(w, x, y + 1, 1, 3);
                r(0xcdb68c, x, y + 2, 1, 1);
                r(k, x, y + 4, 1, 1);
                r(x < 2 ? 0x18403e : 0x25635a, x, y + 5, 1, 12);
                r(0x559282, x, y + 5, 1, 1);
                r(0x163634, x, y + 16, 1, 1);
            }

            g.Restore(z);
        }

        r(k, 22, 42, 1, 9);
        r(k, 57, 42, 1, 9);
        r(0xd5b177, 44, 50, 10, 1);
        r(k, 22, 42, 1, 9);
        r(k, 57, 42, 1, 9);
        r(0xd5b177, 44, 58, 10, 1);
        r(0xb63743, 31, 45, 2, 6);
        r(red, 31, 45, 1, 7);
        if (t >= 4 && t <= 8)
        {
            int d = 8 - 4 * (t - 4);
            for (int a = 0; a < Math.Abs(d); a++)
            {
                int x = 40 + a * Math.Sign(d);
                r(0xe3d4b9, x, 44 - a, 1, a + 3);
            }
        }

        hand(23, 55);
        hand(56, 55);
    }

    static void corn(int x, int y)
    {
        box(0xb16a36, x - 2, y - 2, 5, 5);
        box(gold, x - 2, y - 2, 4, 4);
        r(w, x - 1, y - 2, 2, 2);
    }

    static void movie(int t)
    {
        int h = t >= 4 && t <= 10 ? Math.Min(4, Math.Min(t - 3, 11 - t)) : 0;
        int x = 53 - h * 2, y = 53 - 3 * h;
        for (int a = 0; a <= 10; a++)
        {
            box(k, 52 + (x - 52) * a / 10 - 5, 57 + (y - 57) * a / 10 - 4, 11, 11);
        }

        for (int a = 0; a <= 10; a++)
        {
            box(0x334374, 52 + (x - 52) * a / 10 - 4, 57 + (y - 57) * a / 10 - 3, 9, 9);
        }

        for (int a = 0; a < 6; a++)
            corn(24 + 4 * a, 48 - a % 2);
        for (int a = 0; a < 5; a++)
            corn(26 + 4 * a, 46 - (a * 3 % 4));
        for (int a = 0; a < 13; a++)
        {
            int q = a / 5;
            r(k, 22 + q, 50 + a, 24 - 2 * q, 1);
            r(w, 23 + q, 50 + a, 22 - 2 * q, 1);
            for (int b = -2; b <= 2; b++)
                r(red, 33 + b * (4 - q / 2), 50 + a, 2, 1);
        }

        r(k, 21, 49, 26, 3);
        r(0xffe8bf, 22, 50, 24, 1);
        hand(24, 56);
        box(0x283558, x - 5, y - 3, 11, 10);
        hand(x, y);
        if (t < 7 || t > 12)
            corn(x - 3, y - 4);
    }

    static void beats(int t)
    {
        for (int j = -1; j <= 1; j += 2)
        {
            var z = g.Save();
            g.TranslateTransform(40, 0);
            g.ScaleTransform(j, 1);
            for (int a = 0; a < 21; a++)
            {
                int y = 4 + a * a / 42;
                r(k, a, y, 1, 5);
                r(0x656778, a, y + 1, 1, 2);
                r(0xadaabd, a, y + 1, 1, 1);
            }

            for (int a = 0; a < 12; a++)
            {
                int x = 19 + a / 4;
                r(k, x, 14 + a, 4, 1);
                r(0x848397, x + 1, 14 + a, 2, 1);
            }

            box(k, 16, 23, 10, 15);
            box(0x474959, 17, 24, 8, 13);
            box(0x9d9cac, 20, 25, 5, 10);
            r(0xf3f2ee, 23, 26, 1, 6);
            r(0x191d31, 17, 26, 2, 9);
            g.Restore(z);
        }

        box(k, 15, 49, 50, 15);
        r(0x393a51, 16, 50, 48, 12);
        for (int i = 0; i < 4; i++)
        {
            int x = 19 + i * 4;
            r(k, x, 52, 2, 8);
            r(0xc7cbe0, x - 1, 53 + (i + 1) * 3 % 6, 4, 2);
        }

        for (int j = 0; j < 2; j++)
            for (int a = 0; a < 5; a++)
            {
                int c = new[]
                {
                    0xfb807e,
                    0xf6bc68,
                    0x65dacf,
                    0x89aafc,
                    0xb793f9
                }[a];
                int x = 36 + a * 5, y = 52 + 5 * j;
                r((a + 5 * j) == t % 10 ? w : c, x, y, 4, 4);
                r(0x343146, x, y + 3, 4, 1);
            }

        for (int a = 0; a < 3; a++)
            r(0x70d7b0, 61, 52 + 3 * a, 2, 2);
        int px = 41 + (t / 3 % 3) * 5, py = 50 + (t % 3 == 0 ? 3 : 0);
        for (int n = 0; n <= 10; n++)
        {
            box(k, 52 + (px - 57) * n / 10, 41 + (py - 45) * n / 10, 10, 9);
        }

        for (int n = 0; n <= 10; n++)
        {
            box(0x35426a, 53 + (px - 57) * n / 10, 42 + (py - 45) * n / 10, 8, 7);
        }

        hand(24, 49 + t % 4 / 2);
        hand(px, py);
        for (int i = 0; i < 2; i++)
        {
            int x = 9 + i * 59, y = 25 - i * 8 - t % 4;
            r(blue, x, y, 1, 7);
            r(blue, x, y, 4, 2);
            r(blue, x + 3, y + 2, 1, 1);
            box(blue, x - 3, y + 5, 4, 3);
        }
    }

    static void cake(int id, int t)
    {
        int icing = id == 3 ? 0xa8aff5 : id == 4 ? 0xffb2be : 0xffd67c;
        int basec = id == 3 ? 0x645da2 : id == 4 ? 0xce5266 : 0xb97542;
        if (id == 3)
        {
            box(0xffc755, 9, 12, 9, 10);
            r(0xffc755, 11, 11, 5, 1);
            var st = g.Save();
            g.CompositingMode = CompositingMode.SourceCopy;
            g.FillEllipse(Brushes.Transparent, 12, 10, 8, 9);
            g.Restore(st);
            star(65, 19, gold);
            star(71, 12, 0xa6abe6);
        }

        if (id == 5)
        {
            for (int a = 0; a < 13; a++)
            {
                int x = 53 + a / 3;
                r(k, x - a / 2 - 1, 2 + a, a + 3, 1);
                r(a % 5 < 2 ? 0xff827f : gold, x - a / 2, 2 + a, a + 1, 1);
            }

            box(red, 51, 0, 5, 5);
            r(w, 52, 1, 2, 1);
        }

        if (id > 3)
            for (int i = 0; i < 8; i++)
            {
                int x = i % 2 == 0 ? 7 + i : 68 + i % 4, y = 12 + ((i * 11 + t * 2) % 26);
                r(new[] { red, blue, gold, 0x51b6ae }[i % 4], x, y, 2, 3);
            }

        box(k, 19, 60, 42, 4);
        r(0xc3dded, 20, 61, 40, 2);
        box(k, 23, 49, 34, 13);
        r(basec, 24, 51, 32, 9);
        r(icing, 24, 53, 32, 6);
        r(w, 24, 56, 32, 2);
        box(k, 22, 48, 36, 6);
        box(w, 23, 49, 34, 4);
        for (int i = 0; i < 6; i++)
            box(w, 24 + 5 * i, 51, 4, 3 + i % 2);
        for (int x = 27; x <= 53; x += 26)
        {
            box(red, x - 2, 46, 5, 5);
            r(0xffaca1, x - 1, 47, 1, 2);
            r(0x478059, x - 1, 45, 3, 1);
        }

        for (int i = -1; i <= 1; i++)
        {
            int x = 40 + i * 7;
            int y = 46 + Math.Abs(i);
            r(k, x - 1, y, 3, 5);
            r(i == 0 ? red : blue, x, y, 1, 4);
            r(w, x, y + 2, 1, 1);
            if (id != 4 || t < 7)
            {
                box(0xff993d, x - 1, y - 4, 3, 4);
                r(gold, x, y - 3, 1, 2);
                r(gold, x + (t % 2), y - 5, 1, 1);
            }
            else if (t < 12)
            {
                r(0x9e9aba, x + 1, y - 2 - (t - 7), 2, 1);
                r(0xbbb7bc, x + 2, y - 3 - (t - 7), 1, 1);
            }
        }

        if (id == 4 && t >= 5 && t <= 10)
        {
            r(f, 37, 35, 6, 4);
            var st = g.Save();
            g.ResetTransform();
            box(0x9c4c48, 77, 71, 6, 6);
            r(0xff9286, 79, 75, 2, 1);
            g.Restore(st);
        }

        hand(21, 58);
        hand(59, 58);
    }

    public static Bitmap render(int id, int t)
    {
        if (id == 5)
            id = 6;
        int a = id == 3 ? 8 : 0;
        using (Bitmap p = id == 0 ? Clothes.dress(2, a, 0, 0) : id == 1 || id == 3 ? Art.person(a, t, 0, id == 3) : Clothes.dress(id == 4 ? 0 : 1, a, t, 0))
        {
            Bitmap o = new Bitmap(160, 128);
            using (g = Graphics.FromImage(o))
            {
                setup(g);
                g.ScaleTransform(2, 2);
                if (id == 1)
                {
                    box(k, 10, 29, 60, 35);
                    box(0x812d47, 11, 30, 58, 34);
                    for (int x = 12; x < 69; x += 8)
                        r(0x9a3c51, x, 33, 2, 30);
                }

                g.DrawImage(p, 0, 0, 80, 64);
                if (id == 3)
                {
                    r(f, 37, 36, 6, 4);
                    r(0x9b5354, 38, 38, 4, 1);
                    r(0x9b5354, 37, 37, 1, 1);
                    r(0x9b5354, 42, 37, 1, 1);
                }

                if (id == 0)
                    book(t);
                else if (id == 1)
                    movie(t);
                else if (id == 2)
                    beats(t);
                else
                {
                    if (id >= 5)
                    {
                        r(f, 36, 35, 8, 4);
                        if (id == 5 || t < 3 || t >= 14)
                        {
                            r(0x9d5251, 38, 37, 4, 1);
                            r(0x9d5251, 42, 36, 1, 1);
                            r(0x9d5251, 37, 36, 1, 1);
                        }
                        else
                        {
                            for (int i = -1; i <= 1; i += 2)
                            {
                                var st = g.Save();
                                g.TranslateTransform(40, 6);
                                g.ScaleTransform(i, 1);
                                r(f, 3, 23, 9, 7);
                                r(k, 8, 24, 2, 1);
                                r(k, 5, 25, 3, 1);
                                r(k, 4, 26, 6, 1);
                                r(0xffaa99, 7, 28, 5, 1);
                                g.Restore(st);
                            }

                            r(0x94484c, 37, 35, 6, 1);
                            r(0x94484c, 38, 36, 4, 1);
                            r(0xff9582, 39, 36, 2, 1);
                            r(0x94484c, 39, 37, 2, 1);
                        }
                    }

                    cake(id == 6 ? 5 : id, t);
                }
            }

            return o;
        }
    }

    static void setup(Graphics h)
    {
        h.PixelOffsetMode = PixelOffsetMode.Half;
        h.InterpolationMode = InterpolationMode.NearestNeighbor;
    }
}

class Pet : Form
{
    bool doubleDown;
    const int pad = 104;
    bool ring, allowRing = true, foodDrag;
    int hot = -1, button = -1, hover, away, block, feedback, petX, petDir, petTurns, petTime;
    Point foodPos;
    string[] titles =
    {
        "拉面",
        "梅子饮料",
        "玩手机",
        "睡觉",
        "微笑",
        "衣柜"
    };
    [DllImport("user32.dll")]
    static extern IntPtr WindowFromPoint(Point p);
    Point icon(int i)
    {
        int spread = Math.Min(Width / 2 - 26, 180);
        return new Point(Width / 2 + (int)(spread * (i - 2.5) / 2.5), new int[] { 95, 51, 28, 28, 51, 95 }[i]);
    }

    int buttonAt(Point a)
    {
        if (ring)
            for (int i = 0; i < 6; i++)
            {
                var p = icon(i);
                if ((a.X - p.X) * (a.X - p.X) + (a.Y - p.Y) * (a.Y - p.Y) <= 26 * 26)
                    return i;
            }

        return -1;
    }

    Point mouth()
    {
        return new Point(Width / 2, Height - 34 * scale);
    }

    bool nearMouth(Point p)
    {
        var c = mouth();
        return Math.Abs(p.X - c.X) <= scale * 17 && Math.Abs(p.Y - c.Y) <= scale * 15;
    }

    void shut()
    {
        ring = false;
        hover = away = 0;
        hot = -1;
        block = tick + 12;
        Cursor = Cursors.Default;
    }

    void selectItem(int i)
    {
        shut();
        if (i == 5)
        {
            openPanel();
            return;
        }

        if (i == 4)
        {
            action(1, 48);
            return;
        }

        if (i < 2)
        {
            action(4 + i, i == 0 ? 140 : 120);
            feedback = until;
            return;
        }

        action(i == 2 ? 7 : 8, i == 2 ? 240 : 400);
    }

    void gesture(Point p, bool onPet)
    {
        if (panel != null || !allowRing || held || tick < block)
            return;
        int was = hot;
        hot = buttonAt(p);
        if (ring)
        {
            bool zone = p.X >= 0 && p.X < Width && p.Y >= 0 && p.Y <= pad + 22 * scale;
            if (onPet || zone || hot >= 0)
                away = 0;
            else if (++away > 8)
            {
                shut();
                draw();
                return;
            }

            if (was != hot)
            {
                Cursor = hot < 0 ? Cursors.Default : Cursors.Hand;
                draw();
            }
        }
        else if (!onPet)
            hover = 0;
        else if (++hover >= 16)
        {
            ring = true;
            draw();
        }
    }

    void stroke(Point p)
    {
        if (held || tick < block || show == 1 || show == 8 || buttonAt(p) >= 0)
            return;
        int x = Width / 2;
        int y = Height - 64 * scale;
        if (Math.Abs(p.X - x) > scale * 24 || Math.Abs(p.Y - y) > 12 * scale)
        {
            petTurns = petDir = 0;
            return;
        }

        if (tick - petTime > 12 || petDir == 0 && petTurns == 0 && petTime == 0)
        {
            petX = p.X;
            petTime = tick;
            petDir = petTurns = 0;
            return;
        }

        int dx = p.X - petX;
        if (Math.Abs(dx) < scale * 6)
            return;
        if (petDir != 0 && Math.Sign(dx) != petDir)
            petTurns++;
        petX = p.X;
        petTime = tick;
        petDir = Math.Sign(dx);
        if (petTurns >= 2)
        {
            petDir = petTurns = petTime = 0;
            shut();
            action(1, 48);
            draw();
        }
    }

    void pix(Graphics g, int x, int y, int c, int w = 1, int h = 1)
    {
        using (var brush = new SolidBrush(Color.FromArgb(c >> 16, c >> 8 & 255, c & 255)))
            g.FillRectangle(brush, x * 2, y * 2, w * 2, h * 2);
    }

    void spark(Graphics g, int x, int y, int c)
    {
        pix(g, x, y - 3, c, 1, 7);
        pix(g, x - 3, y, c, 7);
        pix(g, x - 1, y - 1, c, 3, 3);
        pix(g, x, y, 0xfff9de);
    }

    void badge(Graphics g, int i, Point p, bool over, bool bare)
    {
        var state = g.Save();
        g.TranslateTransform(p.X, p.Y - (over ? 3 : 0));
        const int K = 0x232440, W = 0xfff8dc, R = 0xe85858, Y = 0xffba3d;
        if (!bare)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var shadow = new SolidBrush(Color.FromArgb(80, 22, 21, 48)))
                g.FillEllipse(shadow, -24, -21, 48, 48);
            using (var fill = new SolidBrush(Color.FromArgb((over ? 0xffe4a2 : 0xfffaf3) | unchecked((int)0xff000000))))
                g.FillEllipse(fill, -24, -24, 48, 48);
            using (var pen = new Pen(Color.FromArgb(43, 44, 77), 3))
                g.DrawEllipse(pen, -24, -24, 48, 48);
            g.SmoothingMode = SmoothingMode.None;
        }

        if (i == 0)
        {
            for (int z = 0; z < 8; z++)
            {
                pix(g, z - 1, -4 - z / 2, K);
                pix(g, z, -3 - z / 2, K);
            }

            pix(g, -6, -3, Y, 11, 3);
            pix(g, -4, -4, 0x63a774, 3, 3);
            pix(g, -2, -4, W, 4, 3);
            pix(g, -1, -3, Y, 2, 2);
            pix(g, -8, -1, K, 16, 3);
            pix(g, -7, 2, K, 14, 2);
            pix(g, -5, 4, K, 10, 2);
            pix(g, -3, 6, K, 6);
            pix(g, -7, 0, R, 14, 1);
            pix(g, -6, 1, R, 12, 2);
            pix(g, -5, 3, W, 10);
            pix(g, -4, 4, R, 8);
        }

        if (i == 1)
        {
            pix(g, -2, -8, K, 6, 2);
            pix(g, -2, -6, K, 2, 3);
            pix(g, -6, -5, K, 12, 3);
            pix(g, -5, -2, K, 10, 9);
            pix(g, -4, 7, K, 8);
            pix(g, -5, -4, 0xffabbb, 10);
            pix(g, -4, -2, 0xdb5677, 8, 8);
            pix(g, -4, -1, W, 8, 6);
            pix(g, -2, 1, 0xad3053, 4, 3);
            pix(g, 0, 0, 0x4c9867, 3);
            pix(g, -1, 1, 0xff90a6);
        }

        if (i == 2)
        {
            pix(g, -5, -8, K, 10, 16);
            pix(g, -6, -7, K, 12, 14);
            pix(g, -4, -6, 0x8eabe7, 8, 11);
            pix(g, -1, 6, W, 2);
            spark(g, 0, -1, W);
        }

        if (i == 3)
        {
            for (int j = -7; j <= 7; j++)
                for (int a = -7; a <= 7; a++)
                    if (a * a + j * j <= 54 && (a - 3) * (a - 3) + (j + 3) * (j + 3) > 38)
                        pix(g, a, j, 0x5965a3);
            spark(g, 4, -4, Y);
            pix(g, -3, 2, W, 1, 2);
        }

        if (i == 5)
        {
            pix(g, -2, -8, K, 5);
            pix(g, 2, -7, K, 2, 3);
            pix(g, 0, -5, K, 3);
            pix(g, 0, -4, K, 1, 3);
            for (int z = 0; z < 8; z++)
            {
                pix(g, z, -2 + z / 2, K, 1, 2);
                pix(g, -z, -2 + z / 2, K, 1, 2);
            }

            pix(g, -8, 2, K, 17, 2);
            pix(g, -2, 1, 0xf29786, 5, 3);
            pix(g, -1, 2, 0xffedd7, 3);
        }

        if (i == 4)
        {
            spark(g, -3, 2, 0xe78c24);
            spark(g, 3, -4, 0x9561ca);
            pix(g, -5, -6, Y, 2, 2);
            pix(g, 4, 4, 0xef7798, 2, 2);
        }

        g.Restore(state);
    }

    void paintRing(Graphics g)
    {
        if (foodDrag)
        {
            var p = mouth();
            using (var pen = new Pen(nearMouth(foodPos) ? Color.LightGreen : Color.Gold, 3))
            {
                pen.DashStyle = DashStyle.Dot;
                g.DrawEllipse(pen, p.X - 17 * scale, p.Y - 15 * scale, 34 * scale, 30 * scale);
            }

            badge(g, button, foodPos, false, true);
            return;
        }

        if (!ring)
            return;
        for (int i = 0; i < 6; i++)
            badge(g, i, icon(i), hot == i, false);
        if (hot >= 0)
        {
            string text = titles[hot];
            using (var font = new Font("Microsoft YaHei UI", 10, FontStyle.Bold))
            {
                var sz = TextRenderer.MeasureText(text, font);
                int x = Width / 2 - sz.Width / 2;
                g.FillRectangle(Brushes.MidnightBlue, x - 4, 65, sz.Width + 8, sz.Height + 4);
                using (var brush = new SolidBrush(Color.White))
                    g.DrawString(text, font, brush, x, 67);
            }
        }
    }

    int sway;
    bool lifting
    {
        get
        {
            return drag;
        }
    }

    Point releaseAt;
    Rectangle LiftRect
    {
        get
        {
            return new Rectangle(40 * scale, pad + 3 * scale, 80 * scale, 90 * scale);
        }
    }

    void moveHeld(Point p)
    {
        releaseAt = new Point(origin.X + p.X - anchor.X, origin.Y + p.Y - anchor.Y);
        if (!lifting)
        {
            place(releaseAt);
            return;
        }

        var box = LiftRect;
        int x = box.Left + box.Width * 59 / 96, y = box.Top + box.Height * 19 / 108;
        var a = Screen.FromPoint(p).WorkingArea;
        Location = new Point(Math.Max(a.Left - box.Left, Math.Min(a.Right - box.Right, p.X - x)), Math.Max(a.Top - box.Top, Math.Min(a.Bottom - box.Bottom, p.Y - y)));
    }

    void drop()
    {
        if (!drag)
            return;
        drag = false;
        place(releaseAt);
        draw();
    }

    void paintLift(Graphics g, int frame)
    {
        var box = LiftRect;
        float x = box.Left + box.Width * 59f / 96, y = box.Top + box.Height * 19f / 108;
        var state = g.Save();
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
        g.TranslateTransform(x, y);
        g.RotateTransform((float)(3.4 * Math.Sin(frame * Math.PI / 16)));
        g.TranslateTransform(-x, -y);
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
        g.DrawImage(body, box);
        g.Restore(state);
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
        g.DrawImage(grip, box);
    }

    static Bitmap makeBody()
    {
        using (var raw = Lift.paint(false))
        {
            var hi = new Bitmap(384, 432, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using (var canvas = Graphics.FromImage(hi))
            {
                canvas.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
                canvas.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                canvas.DrawImage(raw, 0, 0, 384, 432);
            }

            return hi;
        }
    }

    readonly Bitmap body = makeBody(), grip = Lift.paint(true);
    static string[] names =
    {
        "待机",
        "摸头",
        "戳脸",
        "拎起",
        "吃拉面",
        "喝梅子饮料",
        "发呆",
        "玩手机",
        "睡觉",
        "敲电脑",
        "听歌",
        "看视频",
        "看书",
        "看电影",
        "制作 Beat",
        "月光许愿",
        "吹蜡烛",
        "生日快乐"
    };
    int tick, show, until, manual = -1, typing, trigger, scale = 2;
    int dir;
    volatile bool auto;
    bool held, drag, random = true, fx = true, testing;
    Point anchor, origin, start;
    Random rng = new Random();
    Timer timer = new Timer
    {
        Interval = 50
    };
    ContextMenuStrip menu = new ContextMenuStrip();
    Dictionary<int, Bitmap> cache = new Dictionary<int, Bitmap>();
    volatile bool music, video;
    volatile bool running = true;
    static string root = AppDomain.CurrentDomain.BaseDirectory;
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct Blend
    {
        public byte op, flags, alpha, format;
    }

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool UpdateLayeredWindow(IntPtr h, IntPtr dc, ref Point dest, ref Size size, IntPtr src, ref Point origin, int key, ref Blend blend, int flags);
    [DllImport("gdi32.dll")]
    static extern IntPtr CreateCompatibleDC(IntPtr h);
    [DllImport("gdi32.dll")]
    static extern IntPtr SelectObject(IntPtr h, IntPtr o);
    [DllImport("gdi32.dll")]
    static extern bool DeleteObject(IntPtr o);
    [DllImport("gdi32.dll")]
    static extern bool DeleteDC(IntPtr h);
    protected override CreateParams CreateParams
    {
        get
        {
            var p = base.CreateParams;
            p.ExStyle |= 0x80000 | 0x80;
            return p;
        }
    }

    protected override bool ShowWithoutActivation
    {
        get
        {
            return true;
        }
    }

    void present(Bitmap b)
    {
        IntPtr dc = CreateCompatibleDC(IntPtr.Zero), bmp = b.GetHbitmap(Color.FromArgb(0)), old = SelectObject(dc, bmp);
        var p = Location;
        var z = Point.Empty;
        var sz = b.Size;
        var bl = new Blend
        {
            alpha = 255,
            format = 1
        };
        bool ok = UpdateLayeredWindow(Handle, IntPtr.Zero, ref p, ref sz, dc, ref z, 0, ref bl, 2);
        SelectObject(dc, old);
        DeleteObject(bmp);
        DeleteDC(dc);
        if (!ok && testing)
            throw new Exception("Layer");
    }

    int trying = -1, twinkle, started;
    ClosetPanel panel;
    class ClosetPanel : Form
    {
        Pet pet;
        public ClosetPanel(Pet p)
        {
            pet = p;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = p.TopMost;
            DoubleBuffered = true;
            ClientSize = new Size(515, 150);
            StartPosition = FormStartPosition.Manual;
            KeyPreview = true;
            MouseMove += (o, e) => TryOn(hit(e.Location));
            MouseLeave += delegate
            {
                TryOn(-1);
            };
            MouseClick += (o, e) =>
            {
                if (e.Button != MouseButtons.Left)
                    return;
                if (e.Y < 38 && e.X > Width - 37)
                {
                    Close();
                    return;
                }

                int a = hit(e.Location);
                if (a >= 0)
                    Choose(a);
            };
            KeyDown += (o, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    Close();
            };
            Deactivate += delegate
            {
                if (Visible)
                    Close();
            };
            FormClosed += delegate
            {
                pet.trying = -1;
                pet.panel = null;
                if (!pet.IsDisposed && !pet.Disposing)
                {
                    pet.shut();
                    pet.draw();
                }
            };
        }

        int hit(Point p)
        {
            for (int i = 0; i < outfits.Length; i++)
                if (new Rectangle(10 + 100 * i, 46, 95, 94).Contains(p))
                    return i;
            return -1;
        }

        public void TryOn(int a)
        {
            if (pet.trying == a)
                return;
            pet.trying = a;
            Invalidate();
            pet.draw();
        }

        public void Choose(int id)
        {
            pet.trying = -1;
            pet.wear(id);
            Close();
        }

        static void label(Graphics g, string text, int x, int y, int size, int color, bool bold)
        {
            using (var font = new Font("Microsoft YaHei UI", size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel))
            using (var brush = new SolidBrush(Color.FromArgb(255, color >> 16, color >> 8 & 255, color & 255)))
                g.DrawString(text, font, brush, x - g.MeasureString(text, font).Width / 2, y);
        }

        static void fill(Graphics g, int color, int x, int y, int w, int h)
        {
            using (var br = new SolidBrush(Color.FromArgb(color | unchecked((int)0xff000000))))
                g.FillRectangle(br, x, y, w, h);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            PaintCards(e.Graphics);
        }

        public void PaintCards(Graphics g)
        {
            const int ink = 0x263552, cream = 0xfffbef, blue = 0xc7e3fc;
            g.Clear(Color.FromArgb(38, 53, 82));
            fill(g, cream, 2, 2, 511, 146);
            fill(g, blue, 3, 3, 509, 33);
            fill(g, ink, 2, 36, 511, 2);
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            using (var font = new Font("Segoe UI", 17, FontStyle.Bold, GraphicsUnit.Pixel))
                g.DrawString("ju's wardrobe", font, Brushes.MidnightBlue, 37, 7);
            using (var pen = new Pen(Color.FromArgb(38, 53, 82), 2))
            {
                g.DrawLines(pen, new Point[] { new Point(18, 12), new Point(18, 9), new Point(23, 9), new Point(23, 13), new Point(20, 15), new Point(20, 18), new Point(9, 25), new Point(31, 25), new Point(20, 18) });
                g.DrawLine(pen, 489, 14, 499, 24);
                g.DrawLine(pen, 499, 14, 489, 24);
            }

            for (int i = 0; i < outfits.Length; i++)
            {
                int x = 10 + i * 100;
                bool active = pet.trying == i, chosen = pet.outfit == i;
                fill(g, active ? 0xb8792b : chosen ? ink : 0xb6c7db, x, 46, 95, 94);
                fill(g, active ? 0xffedc2 : chosen ? 0xddeeff : 0xf1f6fa, x + 2, 48, 91, 90);
                g.DrawImage(pet.getSprite(i, 0, 0, 0), x - 3, 52, 100, 80);
                if (chosen)
                {
                    fill(g, ink, x + 4, 50, 14, 14);
                    fill(g, 0xffffff, x + 6, 56, 3, 2);
                    fill(g, 0xffffff, x + 8, 58, 2, 2);
                    for (int j = 0; j < 5; j++)
                        fill(g, 0xffffff, x + 10 + j, 58 - j, 2, 2);
                }
            }
        }
    }

    void openPanel()
    {
        shut();
        draw();
        if (panel != null)
        {
            panel.Activate();
            return;
        }

        panel = new ClosetPanel(this);
        var a = Screen.FromControl(this).WorkingArea;
        int x = Left + (Width - panel.Width) / 2, y = Top + pad - panel.Height - 8;
        if (y < a.Top)
        {
            y = Top + pad;
            x = Right + 5 + panel.Width <= a.Right ? Right + 5 : Left - panel.Width - 5;
        }

        panel.Location = new Point(Math.Max(a.Left, Math.Min(x, a.Right - panel.Width)), Math.Max(a.Top, Math.Min(y, a.Bottom - panel.Height)));
        panel.Show(this);
    }

    int outfit;
    static string[] outfits =
    {
        "红白蓝帽衫",
        "01  灰西装 · 湿发碎刘海",
        "02  酒红运动外套 · 原版中分",
        "03  报童帽 · 圆领针织",
        "04  栗棕碎发 · 奶白翻领"
    };
    void wear(int id)
    {
        birthdayEnd = 0;
        
        outfit = id;
        twinkle = fx ? 18 : 0;
        action(0, 40);
        if (!testing)
            try
            {
                File.WriteAllText(Path.Combine(root, "outfit.txt"), id.ToString());
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }

        draw();
    }

    void closet()
    {
        var group = new ToolStripMenuItem("衣柜");
        for (int i = 0; i < outfits.Length; i++)
        {
            int id = i;
            var choice = new ToolStripMenuItem(outfits[i])
            {
                Checked = outfit == i
            };
            choice.Click += delegate
            {
                wear(id);
            };
            group.DropDownItems.Add(choice);
        }

        menu.Items.Add(group);
        item("打开试衣面板", () => BeginInvoke(new Action(openPanel)));
        menu.Items.Add(new ToolStripSeparator());
    }

    public Pet()
    {
        try
        {
            int picked;
            if (int.TryParse(File.ReadAllText(Path.Combine(root, "outfit.txt")), out picked) && picked >= 0 && picked < outfits.Length)
                outfit = picked;
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }

        FormBorderStyle = FormBorderStyle.None;
        TopMost = true;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        Text = "JJU Pixel";
        SetStyle(ControlStyles.StandardDoubleClick, true);
        var a = Screen.PrimaryScreen.WorkingArea;
        Size = new Size(320, 192 + pad);
        Location = new Point(a.Right - Width - 340, a.Bottom - Height);
        trigger = 1200;
        menu.Font = new Font("Microsoft YaHei UI", 9);
        ContextMenuStrip = menu;
        menu.Opening += delegate
        {
            shut();
            draw();
            buildMenu();
        };
        MouseDown += (o, e) =>
        {
            if (e.Button != MouseButtons.Left)
                return;
            doubleDown = e.Clicks == 2;
            button = buttonAt(e.Location);
            anchor = Cursor.Position;
            origin = Location;
            start = e.Location;
            held = true;
            Capture = true;
            petTurns = petDir = petTime = 0;
            if (button < 0)
            {
                shut();
                draw();
            }
        };
        MouseMove += (o, e) =>
        {
            if (!held)
            {
                stroke(e.Location);
                return;
            }

            int distance = Math.Abs(e.X - start.X) + Math.Abs(e.Y - start.Y);
            if (button >= 0)
            {
                if (button < 2 && distance > 5)
                {
                    foodDrag = true;
                    foodPos = e.Location;
                    draw();
                }

                return;
            }

            int dx = Cursor.Position.X - anchor.X, dy = Cursor.Position.Y - anchor.Y;
            if (!drag && Math.Abs(dx) + Math.Abs(dy) > 5)
            {
                drag = true;
                sway = 0;
                moveHeld(Cursor.Position);
                draw();
                return;
            }

            if (drag)
                moveHeld(Cursor.Position);
        };
        MouseUp += (o, e) =>
        {
            if (e.Button != MouseButtons.Left || !held)
                return;
            held = false;
            Capture = false;
            if (button >= 0)
            {
                int i = button;
                bool ok = foodDrag ? nearMouth(e.Location) : buttonAt(e.Location) == i;
                foodDrag = false;
                button = -1;
                shut();
                if (ok)
                    selectItem(i);
                draw();
                return;
            }

            if (drag)
            {
                drop();
                return;
            }

            if (e.Clicks == 2 || doubleDown)
            {
                doubleDown = false;
                action(1, 48);
                return;
            }

            if (show == 8)
            {
                action(0, 120);
                return;
            }

            int y = (start.Y - Height + spriteH) * 64 / spriteH;
            if (y <= 21)
                action(1, 48);
            else if (y <= 42)
                action(2, 38);
            else
                action(0, 100);
        };
        MouseCaptureChanged += delegate
        {
            if (!Capture && held)
            {
                held = false;
                button = -1;
                foodDrag = false;
                shut();
                drop();
                draw();
            }
        };
        MouseWheel += (o, e) =>
        {
            if (!held)
                zoom(scale + Math.Sign(e.Delta));
        };
        timer.Tick += delegate
        {
            step();
        };
        Shown += delegate
        {
            place(Location);
            draw();
            if (!testing)
            {
                new System.Threading.Thread(watch)
                {
                    IsBackground = true
                }.Start();
                timer.Start();
            }
        };
        FormClosed += delegate
        {
            running = false;
            timer.Stop();
            body.Dispose();
            grip.Dispose();
            foreach (var b in cache.Values)
                b.Dispose();
        };
    }

    void place(Point p)
    {
        var a = Screen.FromPoint(new Point(p.X + Width / 2, p.Y + Height / 2)).WorkingArea;
        Location = new Point(Math.Max(a.Left, Math.Min(a.Right - Width, p.X)), Math.Max(a.Top, Math.Min(a.Bottom - Height, p.Y)));
    }

    int spriteH
    {
        get
        {
            return scale * 80;
        }
    }

    void zoom(int s)
    {
        int x = Left + Width / 2, y = Bottom;
        scale = Math.Max(2, Math.Min(5, s));
        Size = new Size(160 * scale, 96 * scale + pad);
        place(new Point(x - Width / 2, y - Height));
        draw();
    }

    void item(string text, Action fn, bool check = false)
    {
        var a = new ToolStripMenuItem(text)
        {
            Checked = check
        };
        a.Click += delegate
        {
            fn();
        };
        menu.Items.Add(a);
    }

    void action(int a, int length)
    {
        birthdayEnd = 0;
        started = tick;
        feedback = (a == 4 || a == 5) ? tick + length : 0;
        manual = a;
        until = tick + length;
        trigger = until + 1200;
    }

    void buildMenu()
    {
        while (menu.Items.Count > 0)
            menu.Items[0].Dispose();
        closet();
        menu.Items.Add(new ToolStripSeparator());
        item("吃拉面", () => action(4, 140));
        item("喝梅子饮料", () => action(5, 120));
        var group = new ToolStripMenuItem("互动与动作");
        menu.Items.Add(group);
        foreach (int i in new[]
        {
            1,
            2,
            6,
            7,
            8,
            9,
            10,
            11,
            12,
            13,
            14
        }

        )
        {
            int j = i;
            group.DropDownItems.Add(names[j], null, delegate
            {
                action(j, j < 3 ? 48 : 240);
            });
        }

        item("打字及媒体联动", () =>
        {
            auto = !auto;
            typing = 0;
        }, auto);
        item("随机日常动作", () =>
        {
            random = !random;
            trigger = tick + 1200;
        }, random);
        menu.Items.Add(new ToolStripSeparator());
        item("半圆互动栏", () => allowRing = !allowRing, allowRing);
        item("换装星光", () => fx = !fx, fx);
        item("放大", () => zoom(scale + 1));
        item("缩小", () => zoom(scale - 1));
        item("置顶", () => TopMost = !TopMost, TopMost);
        item("退出陪伴版", () => Close());
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Input
    {
        public uint size, time;
    }

    [DllImport("user32.dll")]
    static extern bool GetLastInputInfo(ref Input info);
    [DllImport("user32.dll")]
    static extern short GetAsyncKeyState(int key);
    void watch()
    {
        while (running)
        {
            if (!auto)
            {
                music = video = false;
                System.Threading.Thread.Sleep(500);
                continue;
            }

            try
            {
                var req = GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
                while (req.Status == Windows.Foundation.AsyncStatus.Started)
                    System.Threading.Thread.Sleep(100);
                var mgr = req.GetResults();
                bool a = false, v = false;
                foreach (var s in mgr.GetSessions())
                {
                    var info = s.GetPlaybackInfo();
                    if (info.PlaybackStatus != GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing)
                        continue;
                    string kind = info.PlaybackType.ToString();
                    if (kind == "")
                    {
                        var op = s.TryGetMediaPropertiesAsync();
                        for (int j = 0; j < 10 && op.Status == Windows.Foundation.AsyncStatus.Started; j++)
                            System.Threading.Thread.Sleep(50);
                        if (op.Status == Windows.Foundation.AsyncStatus.Completed)
                            kind = op.GetResults().PlaybackType.ToString();
                    }

                    if (kind == "Video")
                        v = true;
                    else if (kind == "Music")
                        a = true;
                }

                music = a;
                video = v;
            }
            catch
            {
                music = video = false;
            }

            System.Threading.Thread.Sleep(1800);
        }
    }

    int sceneStart, birthdayEnd, birthdayId = -1, pendingBirthday = -1, lastMinute = -1;
    static readonly int[] moments =
    {
        63,
        783,
        793
    };
    string birthdayFile = Path.Combine(root, "birthday.txt");
    void pollBirthday(DateTime now)
    {
        if (now.Month != 1 || now.Day != 3)
            return;
        int minute = now.Hour * 60 + now.Minute, key = now.Year * 10000 + minute;
        int slot = Array.IndexOf(moments, minute);
        if (slot < 0 || lastMinute == key)
            return;
        lastMinute = key;
        try
        {
            if (!testing && File.Exists(birthdayFile) && File.ReadAllText(birthdayFile) == key.ToString())
                return;
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }

        pendingBirthday = slot;
    }

    void startBirthday()
    {
        if (pendingBirthday < 0)
            return;
        birthdayId = 15 + pendingBirthday;
        pendingBirthday = -1;
        birthdayEnd = tick + 320;
        shut();
        if (!testing)
            try
            {
                File.WriteAllText(birthdayFile, lastMinute.ToString());
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
    }

    int lastKey = -100, score;
    int target()
    {
        if (tick < birthdayEnd)
            return birthdayId;
        if (feedback == tick && (manual == 4 || manual == 5))
        {
            manual = 1;
            started = tick;
            until = tick + 36;
        }

        if (until > tick)
            return manual;
        int idle = 0;
        if (!testing)
        {
            Input info = new Input
            {
                size = 8
            };
            if (GetLastInputInfo(ref info))
                idle = unchecked(Environment.TickCount - (int)info.time);
        }

        if (auto && !testing)
        {
            bool down = false;
            for (int key = 65; key <= 90; key++)
                if (GetAsyncKeyState(key) < 0)
                {
                    down = true;
                    break;
                }

            if (down)
            {
                if (tick - lastKey > 16)
                    score = 0;
                lastKey = tick;
                if (++score >= 6)
                    typing = tick + 60;
            }

            if (typing > tick)
                return 9;
            if (video)
                return 13;
            if (music)
                return 10;
        }

        if (random && idle >= 180000)
            return 8;
        if (random && tick >= trigger)
        {
            int m = rng.Next(6, 12);
            if (m >= 9)
                m += 3;
            action(m, m == 8 ? 260 : 180);
            trigger = until + rng.Next(1200, 2400);
            return m;
        }

        return 0;
    }

    void step()
    {
        if (!testing)
            pollBirthday(DateTime.Now);
        if (lifting)
        {
            sway = (sway + 1) % 32;
            draw();
            return;
        }

        if (menu.Visible || held || panel != null)
            return;
        if (twinkle > 0)
        {
            twinkle--;
            if (twinkle == 0)
                draw();
        }

        tick++;
        startBirthday();
        var pt = PointToClient(Cursor.Position);
        int dx = pt.X - Width / 2, dy = pt.Y - (Height - 34 * spriteH / 64);
        dir = Math.Abs(dx) < scale * 3 || Math.Abs(dx) > scale * 65 || Math.Abs(dy) > scale * 56 ? 0 : Math.Sign(dx);
        if (!testing)
            gesture(pt, WindowFromPoint(Cursor.Position) == Handle);
        int want = target();
        if (ring && want != show)
        {
            if (hot >= 0)
                want = show;
            else
                shut();
        }

        if (want != show)
            sceneStart = tick;
        show = want;
        if (twinkle > 0 || show != last || tick % (show >= 12 ? 4 : 3) == 0)
            draw();
    }

    int last = -10;
    Bitmap sprite(int a, int phase, int d)
    {
        return getSprite(outfit, a, phase, d);
    }

    Bitmap getSprite(int outfit, int a, int phase, int d)
    {
        if (a >= 12)
        {
            outfit = 0;
            phase %= 16;
            d = 0;
        }

        int key = outfit * 20000 + a * 1000 + phase * 10 + d;
        Bitmap bm;
        if (!cache.TryGetValue(key, out bm))
        {
            bm = a >= 12 ? Scenes.render(a - 12, phase) : outfit == 0 ? Art.person(a, phase, d) : Clothes.dress(outfit - 1, a, phase, d);
            cache.Add(key, bm);
        }

        return bm;
    }

    Bitmap compose()
    {
        var image = new Bitmap(Width, Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
        using (Graphics g = Graphics.FromImage(image))
        {
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
            if (lifting)
            {
                paintLift(g, sway);
                return image;
            }

            if (trying >= 0)
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.DrawImage(getSprite(trying, 0, 0, 0), Width / 2 - 50 * scale, Height - spriteH, 100 * scale, spriteH);
                return image;
            }

            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            var sp = sprite(show, show >= 12 ? Math.Max(0, (tick - sceneStart) / 4) % 16 : show == 1 ? Math.Min(16, Math.Max(0, (tick - started) / 2)) : show == 4 || show == 5 ? Math.Max(0, (tick - started) / 3) % 32 : (tick / 3) % 32, show == 0 ? dir : 0);
            g.DrawImage(sp, Width / 2 - 50 * scale, Height - spriteH, 100 * scale, spriteH);
            if (twinkle > 0)
            {
                for (int i = 0; i < 6; i++)
                {
                    int x = Width / 2 + (i % 2 == 0 ? -1 : 1) * scale * (28 + (i * 3 + twinkle) % 9);
                    int y = Height - scale * (16 + i * 10 + (18 - twinkle));
                    g.TranslateTransform(x, y);
                    spark(g, 0, 0, i % 2 == 0 ? 0xffbe42 : 0x83b6f9);
                    g.ResetTransform();
                }
            }

            paintRing(g);
        }

        return image;
    }

    void draw()
    {
        last = show;
        using (var img = compose())
            present(img);
    }

    void check()
    {
        testing = true;
        Shown += delegate
        {
            try
            {
                for (int a = 12; a <= 17; a++)
                    for (int j = 0; j < 16; j++)
                        sprite(a, j, 0);
                pollBirthday(new DateTime(2028, 1, 4, 1, 3, 0));
                pollBirthday(new DateTime(2028, 1, 3, 13, 12, 0));
                if (pendingBirthday != -1)
                    throw new Exception("date guard");
                for (int year = 2028; year <= 2029; year++)
                    for (int slot = 0; slot < 3; slot++)
                    {
                        var date = new DateTime(year, 1, 3).AddMinutes(new[] { 63, 783, 793 }[slot]);
                        pollBirthday(date);
                        for (int i = 0; i < 15; i++)
                            step();
                        if (show != 15 + slot)
                            throw new Exception("birthday");
                        pollBirthday(date.AddSeconds(40));
                        if (pendingBirthday != -1)
                            throw new Exception("repeat");
                        tick = birthdayEnd;
                        trigger = tick + 1200;
                        for (int i = 0; i < 15; i++)
                            step();
                        if (show != 0)
                            throw new Exception("return");
                    }

                until = 0;
                buildMenu();
                foreach (int actionId in new[]
                {
                    12,
                    13,
                    14
                }

                )
                {
                    bool found = false;
                    foreach (ToolStripItem entry in menu.Items)
                    {
                        var group = entry as ToolStripMenuItem;
                        if (group == null || group.Text != "互动与动作")
                            continue;
                        foreach (ToolStripItem op in group.DropDownItems)
                            if (op.Text == names[actionId])
                            {
                                op.PerformClick();
                                found = true;
                                break;
                            }
                    }

                    for (int j = 0; j < 15; j++)
                        step();
                    if (!found || show != actionId)
                        throw new Exception("scene menu");
                }

                until = 0;
                for (int j = 0; j < 15; j++)
                    step();
                buildMenu();
                buildMenu();
                selectItem(5);
                int was = outfit;
                panel.TryOn((was + 1) % outfits.Length);
                if (trying == was || outfit != was)
                    throw new Exception("hover");
                panel.TryOn(-1);
                if (trying != -1 || outfit != was)
                    throw new Exception("cancel");
                panel.Choose(4);
                if (outfit != 4 || panel != null)
                    throw new Exception("select");
                for (int id = 0; id < outfits.Length; id++)
                {
                    ((ToolStripMenuItem)menu.Items[0]).DropDownItems[id].PerformClick();
                    if (outfit != id)
                        throw new Exception("closet");
                    for (int a = 0; a < 12; a++)
                        for (int t = 0; t < 32; t++)
                            sprite(a, t, 0);
                }

                for (int i = 0; i < 13; i++)
                    step();
                if (show != 0)
                    throw new Exception("change");
                foreach (int y in new[]
                {
                    60 + pad,
                    110 + pad
                }

                )
                {
                    var e = new MouseEventArgs(MouseButtons.Left, 1, 160, y, 0);
                    OnMouseDown(e);
                    OnMouseUp(e);
                    step();
                    if (show != (y == 60 + pad ? 1 : 2))
                        throw new Exception("click");
                }

                var ev = new MouseEventArgs(MouseButtons.Left, 1, 160, 62, 0);
                int pre = show;
                OnMouseDown(ev);
                anchor.Offset(-14, 0);
                OnMouseMove(ev);
                if (!drag || !lifting)
                    throw new Exception("drag");
                for (int j = 0; j < 32; j++)
                    step();
                OnMouseUp(ev);
                if (held || drag || show != pre)
                    throw new Exception("restore");
                for (int j = 0; j < 14; j++)
                    step();
                action(4, 120);
                step();
                OnMouseDown(ev);
                anchor.Offset(-14, 0);
                OnMouseMove(ev);
                step();
                OnMouseUp(ev);
                step();
                if (show != 4)
                    throw new Exception("meal");
                for (int i = 1; i < 12; i++)
                {
                    action(i, 20);
                    step();
                    if (show != i)
                        throw new Exception("motion");
                }

                for (int t = 0; t < 14; t++)
                    step();
                foreach (int sz in new[]
                {
                    2,
                    3,
                    4,
                    5,
                    2
                }

                )
                {
                    zoom(sz);
                    foreach (int py in new[]
                    {
                        14,
                        31
                    }

                    )
                    {
                        var point = new MouseEventArgs(MouseButtons.Left, 1, Width / 2, Height - spriteH + py * spriteH / 64, 0);
                        OnMouseDown(point);
                        OnMouseUp(point);
                        step();
                        if (show != (py == 14 ? 1 : 2))
                            throw new Exception("scale");
                    }
                }

                tick += 14;
                var center = new Point(Width / 2, Height - 50 * scale);
                for (int j = 0; j < 16; j++)
                {
                    tick++;
                    gesture(center, true);
                }

                if (!ring)
                    throw new Exception("hover");
                for (int i = 0; i < 6; i++)
                    if (buttonAt(icon(i)) != i)
                        throw new Exception("hit");
                for (int i = 0; i < 2; i++)
                {
                    ring = true;
                    var p = icon(i);
                    var evt = new MouseEventArgs(MouseButtons.Left, 1, p.X, p.Y, 0);
                    OnMouseDown(evt);
                    var q = mouth();
                    var moved = new MouseEventArgs(MouseButtons.Left, 1, q.X, q.Y, 0);
                    OnMouseMove(moved);
                    if (!foodDrag)
                        throw new Exception("feed grab");
                    OnMouseUp(moved);
                    step();
                    if (show != 4 + i)
                        throw new Exception("feed");
                }

                selectItem(4);
                step();
                if (show != 1)
                    throw new Exception("smile");
                for (int j = 0; j < 55; j++)
                    step();
                if (show != 0)
                    throw new Exception("idle");
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
                Environment.ExitCode = 4;
            }

            Close();
        };
    }

    [STAThread]
    static void Main(string[] args)
    {
        Application.EnableVisualStyles();
        Art.act = 0;
        using (var p = new Pet())
        {
            if (args.Length != 0 && args[0] == "check")
                p.check();
            Application.Run(p);
        }
    }
}


