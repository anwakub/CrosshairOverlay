namespace CrosshairOverlay
{
    public enum CrosshairStyle
    {
        Circle,           // วงกลม (เดิม)
        Dot,              // จุดเดี่ยว
        Cross,            // กากบาทแบบเต็ม
        CrossGap,         // กากบาทมีช่องว่างตรงกลาง
        TShape,           // รูป T
        Square,           // สี่เหลี่ยม
        SquareGap,        // สี่เหลี่ยมมีช่องว่าง
        Plus,             // เครื่องหมายบวก
        CircleDot,        // วงกลม + จุดกลาง (Hybrid)
        CrossCircle,      // กากบาท + วงกลม (Hybrid)
        Brackets,         // วงเล็บ 4 มุม
        ValorantStyle     // สไตล์ Valorant (กากบาท + จุดกลาง)
    }
}
