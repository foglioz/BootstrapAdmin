// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Shared.Extensions;

namespace BootstrapClient.Web.Shared.Messages;

/// <summary>
/// 
/// </summary>
public class Message1ACF52 : BaseReceiveMessage
{
    private int _validLength;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="data"></param>
    /// <param name="validLength"></param>
    public Message1ACF52(byte[] data, int validLength) : base(data)
    {
        _validLength = validLength;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool Valid()
    {
        //获取报文 头部 数据包 长度 数量
        var length = Convert.ToInt32(string.Join("", Header.Skip(6).Select(i => i.ToString("X"))), 16);
        //
        return _validLength == length +1 ;
    }
    /// <summary>
    /// 
    /// </summary>
    
    public List<Cxapidqlog2v1Entity> Parse()
    {
        var items = new List<Cxapidqlog2v1Entity>();
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "T001",
            DSBBS = "0xC0",
            DSYSZ = Header.Take(2).ToBinString()
        });
        var dataString = Header.Skip(2).Take(2).ToBinString();
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "T002",
            DSBBS = "0xC0",
            // 版本号 3 bit
            DSYSZ = dataString.Substring(0, 3)
        });
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "T003",
            DSBBS = "0xC0",
            // 类型 3 bit
            DSYSZ = dataString.Substring(3, 1)
        });
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "T004",
            DSBBS = "0xC0",
            // 副导头标识 1 bit
            DSYSZ = dataString.Substring(4, 1)
        });
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "T005",
            DSBBS = "0xC0",
            // 应用过程标识（APID） 11bit 高7位
            DSYSZ = dataString.Substring(5, 7)
        });

        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "T006",
            DSBBS = "0xC0",
            // 应用过程标识（APID） 11bit 第4位
            DSYSZ = dataString.Substring(11, 4)
        });

        var dataString1 = Header.Skip(4).Take(2).ToBinString();

        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "T007",
            DSBBS = "0xC0",
            // 分组标志 2 bit
            DSYSZ = dataString1.Substring(0, 2)
        });

        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "T008",
            DSBBS = "0xC0",
            // 分组标志 2 bit
            DSYSZ = dataString1.Substring(2, 14)
        });
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "T009",
            DSBBS = "0xC0",
            // 分组标志 2 bit
            DSYSZ = Header.Skip(6).Take(2).ToBinString()
        });
        int tmt101 = Convert.ToInt32(Body.Skip(1).Take(2).ToBinString(), 2);
        
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT101",
            DSBBS = "0xC0",
            // 母线电压 16
            DSYSZ = Body.Take(2).ToBinString(),
            DSYSZ16 = $"{tmt101.ToString("X2")}",
            DSGCZ = $"{tmt101}"
        });
        int tmt102 = Convert.ToInt32(Body.Skip(3).Take(2).ToBinString(), 2);

        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT102",
            DSBBS = "0xC0",
            // 母线电流 16
            DSYSZ = Body.Skip(3).Take(2).ToBinString(),
            DSYSZ16 = $"{tmt102.ToString("X2")}",
            DSGCZ = $"{tmt102}"
        });
        int tmt103 = Convert.ToInt32(Body.Skip(5).Take(2).ToBinString(), 2);
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT103",
            DSBBS = "0xC0",
            // 阳极电源输出电压 16
            DSYSZ = Body.Skip(5).Take(2).ToBinString(),
            DSYSZ16 = $"{tmt103.ToString("X2")}",
            DSGCZ = $"{tmt103}"
        });
        int tmt104 = Convert.ToInt32(Body.Skip(7).Take(2).ToBinString(), 2);

        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT104",
            DSBBS = "0xC0",
            // 阳极电源输出电流 16
            DSYSZ = Body.Skip(7).Take(2).ToBinString(),
            DSYSZ16 = $"{tmt104.ToString("X2")}",
            DSGCZ = $"{tmt104}"
        });
        int tmt105 = Convert.ToInt32(Body.Skip(9).Take(2).ToBinString(), 2);
        var gcl = "";
        if (tmt105 > 0.00001)
        {
            float gcln = (float)tmt105 / 180f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT105",
            DSBBS = "0xC0",
            //阴极加热电源输出电压  16
            DSYSZ = Body.Skip(9).Take(2).ToBinString(),
            DSYSZ16 = $"{tmt105.ToString("X2")}",
            DSGCZ = gcl
        });
        int tmt106 = Convert.ToInt32(Body.Skip(11).Take(2).ToBinString(), 2);
        if (tmt106 > 0.00001)
        {
            float gcln = (float)tmt106 / 1000f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }

        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT106",
            DSBBS = "0xC0",
            // 阴极加热电源输出电流  16
            DSYSZ = Body.Skip(11).Take(2).ToBinString(),
            DSYSZ16 = $"{tmt106.ToString("X2")}",
            DSGCZ = gcl
        });

        int tmt107 = Convert.ToInt32(Body.Skip(13).Take(2).ToBinString(), 2);
        if (tmt107 > 0.00001)
        {
            float gcln = (float)tmt107 / 180f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT107",
            DSBBS = "0xC0",
            // 阴极点火电源输出电压 16
            DSYSZ = Body.Skip(13).Take(2).ToBinString(),
            DSYSZ16 = $"{tmt107.ToString("X2")}",
            DSGCZ = gcl
        });
        int tmt108 = Convert.ToInt32(Body.Skip(15).Take(2).ToBinString(), 2);
        if (tmt108 > 0.00001)
        {
            float gcln = (float)tmt108 / 1000f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT108",
            DSBBS = "0xC0",
            // 阴极触持电流 16
            DSYSZ = Body.Skip(15).Take(2).ToBinString(),
            DSYSZ16 = $"{tmt108.ToString("X2")}",
            DSGCZ = gcl
        });
        int tmt109 = Convert.ToInt32(Body.Skip(17).Take(2).ToBinString(), 2);
        if (tmt109 > 0.00001)
        {
            float gcln = (float)tmt109 / 180f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT109",
            DSBBS = "0xC0",
            // 阴极触持电压 16
            DSYSZ = Body.Skip(17).Take(2).ToBinString(),
            DSYSZ16 = $"{tmt109.ToString("X2")}",
            DSGCZ = gcl
        });
        int tmt110 = Convert.ToInt32(Body.Skip(19).Take(2).ToBinString(), 2);     

        if (tmt110 > 0.00001)
        {
            float gcln = (float)tmt110 / 1000f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT110",
            DSBBS = "0xC0",
            // 励磁电流 16
            DSYSZ = Body.Skip(19).Take(2).ToBinString(),
            DSYSZ16 = $"{tmt110.ToString("X2")}" ,
            DSGCZ = gcl
        });

        int tmt111 = Convert.ToInt32(Body.Skip(21).Take(2).ToBinString(), 2);
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT111",
            DSBBS = "0xC0",
            // 当前有效点火时长 16
            DSYSZ = Body.Skip(21).Take(2).ToBinString(),
            DSYSZ16 = $"{tmt111.ToString("X2")}",
            DSGCZ = $"{ tmt111 }"
        });

        int tmt112 = Convert.ToInt32(Body.Skip(23).Take(1).ToBinString(), 2);
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT112",
            DSBBS = "0xC0",
            // 复位次数计数 8
            DSYSZ = Body.Skip(23).Take(1).ToBinString(),
            DSYSZ16 = $"{tmt112.ToString("X2")}",
            DSGCZ = $"{tmt112}"
        });

        int tmt113 = Convert.ToInt32(Body.Skip(24).Take(1).ToBinString(), 2);
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT113",
            DSBBS = "0xC0",
            // 流量控制模式 8
            DSYSZ = Body.Skip(24).Take(1).ToBinString(),
            DSYSZ16 = $"{tmt113.ToString("X2")}",
            DSGCZ = $"{tmt113}"
        });
        int tmt114 = Convert.ToInt16(Body.Skip(25).Take(1).ToBinString(), 2);
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT114",
            DSBBS = "0xC0",
            // 当前工作模式 8
            DSYSZ = Body.Skip(25).Take(1).ToBinString(),
            DSYSZ16 = $"{tmt114.ToString("X2")}",
            DSGCZ = $"{tmt114}"
        });
        var dataString2 = Body.Skip(26).Take(1).ToBinString(8);
        int tmt115 = Convert.ToInt32(dataString2.Substring(0, 4));
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT115",
            DSBBS = "0xC0",
            // 阴极在轨除气激活软件自主流程
            DSYSZ = dataString2.Substring(0, 4),
            DSYSZ16 = $"{tmt115.ToString("X2")}",
            DSGCZ = $"{tmt115}"
        });
        int tmt116 = Convert.ToInt32(dataString2.Substring(4, 4));
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT116",
            DSBBS = "0xC0",
            // PPU待机准备软件自主流程
            DSYSZ = dataString2.Substring(4, 4),
            DSYSZ16 = $"{tmt116.ToString("X2")}",
            DSGCZ = $"{tmt116}"
        });

        var dataString3 = Body.Skip(27).Take(1).ToBinString(8);
        int tmt117 = Convert.ToInt32(dataString3.Substring(0, 4));
        
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT117",
            DSBBS = "0xC0",
            // 电推进点火软件自主流程
            DSYSZ = dataString3.Substring(0, 4),
            DSYSZ16 = $"{tmt117.ToString("X2")}",
            DSGCZ = $"{tmt117}"
        });
        int tmt118 = Convert.ToInt32(dataString3.Substring(4, 4));
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT118",
            DSBBS = "0xC0",
            // PPU关机软件自主流程
            DSYSZ = dataString3.Substring(4, 4),
            DSYSZ16 = $"{tmt118.ToString("X2")}",
            DSGCZ = $"{tmt118}"
        });

        int tmt119 = Convert.ToInt32(Body.Skip(28).Take(3).ToBinString(24), 2);
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT119",
            DSBBS = "0xC0",
            // PPU自检结果 24
            DSYSZ = Body.Skip(27).Take(3).ToBinString(24),
            DSYSZ16 = $"{tmt119.ToString("X2")}",
            DSGCZ = $"{tmt119}"
        });
        int tmt120 = Convert.ToInt32(Body.Skip(31).Take(2).ToBinString(), 2);
        if (tmt120 > 0.00001)
        {
            float gcln = (float)tmt120 / 500f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT120",
            DSBBS = "0xC0",
            // 阳极电流变化率估计值 16
            DSYSZ = Body.Skip(30).Take(2).ToBinString(),
            DSYSZ16 = $"{tmt120.ToString("X2")}",
            DSGCZ = gcl
        });
        int tmt121 = Convert.ToInt32(Body.Skip(33).Take(2).ToBinString(), 2);
        if (tmt121 > 0.00001)
        {
            float gcln = tmt121 / 1000f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT121",
            DSBBS = "0xC0",
            // 比例阀增量控制电流 16
            DSYSZ = Body.Skip(32).Take(2).ToBinString(),
            DSYSZ16 = $"{tmt121.ToString("X2")}",
            DSGCZ = gcl
        });
        int tmt122 = Convert.ToInt32(Body.Skip(35).Take(2).ToBinString(), 2);
        if (tmt122 > 0.00001)
        {
            float gcln = (float)tmt122 / 100f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT122",
            DSBBS = "0xC0",
            // 阴极加热时间 16
            DSYSZ = Body.Skip(34).Take(2).ToBinString(),
            DSYSZ16 = $"{tmt122.ToString("X2")}",
            DSGCZ = gcl
        });
        int tmt123 = Convert.ToInt32(Body.Skip(37).Take(2).ToBinString(), 2);
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT123",
            DSBBS = "0xC0",
            // 推力器启动时间 16
            DSYSZ = Body.Skip(36).Take(2).ToBinString(),
            DSYSZ16 = $"{tmt123.ToString("X2")}",
            DSGCZ = $"{tmt123}"
        });





        var dataString4 = Body.Skip(39).Take(1).ToBinString(8);
        int tmt124 = Convert.ToInt32(dataString4.Substring(0, 1));
        if (tmt124 == 1)
        {
            gcl = $"开";
        }
        else if (tmt124 == 0)
        {
            gcl = $"关";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT124",
            DSBBS = "0xC0",
            // 阳极电流自主闭环开关
            DSYSZ = dataString4.Substring(0, 1),
            DSYSZ16 = $"{tmt124.ToString("X2")}",
            DSGCZ = gcl
        });

       int tmt125 = Convert.ToInt32(dataString4.Substring(1, 1));
        if (tmt125 == 1)
        {
            gcl = $"开";
        }
        else if (tmt125 == 0)
        {
            gcl = $"关";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT125",
            DSBBS = "0xC0",
            // 自锁阀自主开关
            DSYSZ = dataString4.Substring(1, 1),
            DSYSZ16 = $"{tmt125.ToString("X2")}",
            DSGCZ = gcl
        });
        int tmt126 = Convert.ToInt32(dataString4.Substring(2, 1));
        if (tmt126 == 1)
        {
            gcl = $"故障";
        }
        else if (tmt126 == 0)
        {
            gcl = $"正常";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT126",
            DSBBS = "0xC0",
            // RS422通信校验和不对
            DSYSZ = dataString4.Substring(2, 1),
            DSYSZ16 = $"{tmt126.ToString("X2")}",
            DSGCZ = gcl
        });
        int tmt127 = Convert.ToInt32(dataString4.Substring(3, 1));
        if (tmt127 == 1)
        {
            gcl = $"是";
        }
        else if (tmt127 == 0)
        {
            gcl = $"否";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT127",
            DSBBS = "0xC0",
            // 断电复位
            DSYSZ = dataString4.Substring(3, 1),
            DSYSZ16 = $"{tmt127.ToString("X2")}",
            DSGCZ = gcl
        });
        int tmt128 = Convert.ToInt32(dataString4.Substring(4, 1));
        if (tmt128 == 1)
        {
            gcl = $"使能";
        }
        else if (tmt128 == 0)
        {
            gcl = $"屏蔽";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT128",
            DSBBS = "0xC0",
            // 看门狗使能/屏蔽
            DSYSZ = dataString4.Substring(4, 1),
            DSYSZ16 = $"{tmt128.ToString("X2")}",
            DSGCZ = gcl
        });
        int tmt129 = Convert.ToInt32(dataString4.Substring(5, 1));
        if (tmt129 == 0)
        {
            gcl = $"否";
        }
        else if (tmt129 == 1)
        {
            gcl = $"是";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT129",
            DSBBS = "0xC0",
            // 推力器固定启动时间超时与否
            DSYSZ = dataString4.Substring(5, 1),
            DSYSZ16 = $"{tmt129.ToString("X2")}",
            DSGCZ = gcl
        });
        int tmt130 = Convert.ToInt32(dataString4.Substring(6, 1));
        if (tmt130 == 0)
        {
            gcl = $"屏蔽";
        }
        else if (tmt130 == 1)
        {
            gcl = $"使能";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT130",
            DSBBS = "0xC0",
            // 比例阀固定开环控制标志
            DSYSZ = dataString4.Substring(6, 1),
            DSYSZ16 = $"{tmt130.ToString("X2")}",
            DSGCZ = gcl
        });
        int tmt131 = Convert.ToInt32(dataString4.Substring(7, 1));
        if (tmt131 == 0)
        {
            gcl = $"屏蔽";
        }
        else if (tmt131 == 1)
        {
            gcl = $"使能";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT131",
            DSBBS = "0xC0",
            // 比例阀固定开环控制标志
            DSYSZ = dataString4.Substring(7, 1),
            DSYSZ16 = $"{tmt131.ToString("X2")}",
            DSGCZ = gcl
        });


        int tmt132 = Convert.ToInt32(Body.Skip(40).Take(1).ToBinString(8), 2);
        var tmt132_16 = $"{tmt132.ToString("X2")}";
        if (tmt132_16 == "90")
        {
            gcl = $"下游供气管路放气";
        }
        else if (tmt132_16 == "91")
        {
            gcl = $"贮供流量调节阶段";
        }
        else if (tmt132_16 == "92")
        {
            gcl = $"推力器阴极7.5A/4A加热与阴极暂态";
        }
        else if (tmt132_16 == "93")
        {
            gcl = $"推力器阳极暂态点火阶段";
        }
        else if (tmt132_16 == "94")
        {
            gcl = $"推力器阳极稳态点火，产生推力阶段";
        }
        else if (tmt132_16 == "96")
        {
            gcl = $"除气稳态";
        }
        else if (tmt132_16 == "9F")
        {
            gcl = $"推力器电源与控制阀关闭和点火退出阶段";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT132",
            DSBBS = "0xC0",
            // 电推进工作子模式字 8
            DSYSZ = Body.Skip(40).Take(1).ToBinString(8),
            DSYSZ16 = $"{tmt132.ToString("X2")}",
            DSGCZ = gcl
        });
        int tmt133 = Convert.ToInt32(Body.Skip(41).Take(2).ToBinString(), 2);
        if (tmt133 > 0.00001)
        {
            float gcln = (float)tmt133 / 1000f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }

        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT133",
            DSBBS = "0xC0",
            // 阳极电源输出电流滤波值 16
            DSYSZ = Body.Skip(41).Take(2).ToBinString(),
            DSYSZ16 = $"{tmt133.ToString("X2")}",
            DSGCZ = gcl
        });

        int tmt134 = Convert.ToInt32(Body.Skip(43).Take(2).ToBinString(), 2);

        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT134",
            DSBBS = "0xC0",
            // 推力器点火累计开机次数 16
            DSYSZ = Body.Skip(43).Take(2).ToBinString(),
            DSYSZ16 = $"{tmt134.ToString("X2")}",
            DSGCZ = $"{tmt134}"
        });
        var dataString5 = Body.Skip(45).Take(1).ToBinString(8);

        int tmt135 = Convert.ToInt32(dataString5.Substring(0, 1));
        if (tmt135 == 1)
        {
            gcl = $"主";
        }
        else if (tmt135 == 0)
        {
            gcl = $"备";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT135",
            DSBBS = "0xC0",
            //  电磁阀1主备切换
            DSYSZ = dataString5.Substring(0, 1),
            DSYSZ16 = $"{tmt135.ToString("X")}",
            DSGCZ = gcl
        });
        int tmt136 = Convert.ToInt32(dataString5.Substring(1, 1));
        if (tmt136 == 1)
        {
            gcl = $"主";
        }
        else if (tmt136 == 0)
        {
            gcl = $"备";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT136",
            DSBBS = "0xC0",
            // 电磁阀2主备切换
            DSYSZ = dataString5.Substring(1, 1),
            DSYSZ16 = $"{tmt136.ToString("X")}",
            DSGCZ = gcl
        });
        int tmt137 = Convert.ToInt32(dataString5.Substring(2, 1));
        if (tmt137 == 1)
        {
            gcl = $"主";
        }
        else if (tmt137 == 0)
        {
            gcl = $"备";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT137",
            DSBBS = "0xC0",
            // 电磁阀3主备切换
            DSYSZ = dataString5.Substring(2, 1),
            DSYSZ16 = $"{tmt137.ToString("X")}",
            DSGCZ = gcl
        });

        int tmt138 = Convert.ToInt32(dataString5.Substring(3, 1));
        if (tmt138 == 1)
        {
            gcl = $"使能";
        }
        else if (tmt138 == 0)
        {
            gcl = $"禁止";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT138",
            DSBBS = "0xC0",
            // 电磁阀1使能/禁止
            DSYSZ = dataString5.Substring(3, 1),
            DSYSZ16 = $"{tmt138.ToString("X")}",
            DSGCZ = gcl
        });

        int tmt139 = Convert.ToInt32(dataString5.Substring(4, 1));
        if (tmt139 == 1)
        {
            gcl = $"使能";
        }

        else if (tmt139 == 0)
        {
            gcl = $"禁止";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT139",
            DSBBS = "0xC0",
            //  电磁阀2使能/禁止
            DSYSZ = dataString5.Substring(4, 1),
            DSYSZ16 = $"{tmt139.ToString("X")}",
            DSGCZ = gcl
        });

        int tmt140 = Convert.ToInt32(dataString5.Substring(5, 1));
        if (tmt140 == 1)
        {
            gcl = $"使能";
        }

        else if (tmt140 == 0)
        {
            gcl = $"禁止";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT140",
            DSBBS = "0xC0",
            //  电磁阀3使能/禁止
            DSYSZ = dataString5.Substring(5, 1),
            DSYSZ16 = $"{tmt140.ToString("X2")}",
            DSGCZ = gcl
        });

        int tmt141 = Convert.ToInt32(dataString5.Substring(6, 1));
        if (tmt141 == 1)
        {
            gcl = $"使能";
        }

        else if (tmt141 == 0)
        {
            gcl = $"禁止";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT141",
            DSBBS = "0xC0",
            //  贮供单元使能/禁止
            DSYSZ = dataString5.Substring(6, 1),
            DSYSZ16 = $"{tmt141.ToString("X")}",
            DSGCZ = gcl
        });

        int tmt142 = Convert.ToInt32(dataString5.Substring(7, 1));
        if (tmt142 == 1)
        {
            gcl = $"使能";
        }

        else if (tmt142 == 0)
        {
            gcl = $"禁止";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT142",
            DSBBS = "0xC0",
            //  PPCU使能/禁止
            DSYSZ = dataString5.Substring(7, 1),
            DSYSZ16 = $"{tmt142.ToString("X")}",
            DSGCZ = gcl
        });

        var dataString6 = Body.Skip(46).Take(1).ToBinString(8);

        int tmt143 = Convert.ToInt32(dataString6.Substring(0, 1));
        if (tmt143 == 1)
        {
            gcl = $"使能";
        }
        else if (tmt143 == 0)
        {
            gcl = $"禁止";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT143",
            DSBBS = "0xC0",
            // 比例阀输出固定输出使能/禁止
            DSYSZ = dataString6.Substring(0, 1),
            DSYSZ16 = $"{tmt143.ToString("X")}",
            DSGCZ = gcl
        });
        int tmt144 = Convert.ToInt32(dataString6.Substring(1, 1));
        if (tmt144 == 1)
        {
            gcl = $"使能";
        }
        else if (tmt144 == 0)
        {
            gcl = $"禁止";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT144",
            DSBBS = "0xC0",
            // 比例阀输出固定输出使能/禁止
            DSYSZ = dataString6.Substring(1, 1),
            DSYSZ16 = $"{tmt144.ToString("X")}",
            DSGCZ = gcl
        });
        int tmt145 = Convert.ToInt32(dataString6.Substring(2, 1));
        if (tmt145 == 1)
        {
            gcl = $"使能";
        }
        else if (tmt145 == 0)
        {
            gcl = $"禁止";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT145",
            DSBBS = "0xC0",
            // 比例阀输出固定输出使能/禁止
            DSYSZ = dataString6.Substring(2, 1),
            DSYSZ16 = $"{tmt145.ToString("X")}",
            DSGCZ = gcl
        });
        int tmt146 = Convert.ToInt32(dataString6.Substring(3, 1));
        if (tmt146 == 1)
        {
            gcl = $"使能";
        }
        else if (tmt146 == 0)
        {
            gcl = $"禁止";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT146",
            DSBBS = "0xC0",
            // 比例阀输出固定输出使能/禁止
            DSYSZ = dataString6.Substring(3, 1),
            DSYSZ16 = $"{tmt146.ToString("X")}",
            DSGCZ = gcl
        });
        int tmt147 = Convert.ToInt32(dataString6.Substring(4, 4));
        items.Add(new Cxapidqlog2v1Entity()
        {
            ID = "",
            DSSIDN = "TMT147",
            DSBBS = "0xC0",
            // 备用1
            DSYSZ = dataString6.Substring(4, 4),
            DSYSZ16 = $"{tmt147.ToString("X2")}",
            DSGCZ = "备用1"
        });


        return items;
    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Cxapidqlog2Entity ParseLog()
    {
        var ret = new Cxapidqlog2Entity();
        // 标识符 16 bit
        ret.T001 = Header.Take(2).ToBinString();
        var dataString = Header.Skip(2).Take(2).ToBinString();
        // 版本号 3 bit
        ret.T002 = dataString.Substring(0, 3);
        // 类型 1bit
        ret.T003 = dataString.Substring(3, 1);
        //副导头标识 1bit
        ret.T004 = dataString.Substring(4, 1);
        //应用过程标识（APID） 11bit 高7位
        ret.T005 = dataString.Substring(5, 7);
        //应用过程标识（APID） 11bit 第4位
        ret.T006 = dataString.Substring(11, 4);
        var dataString1 = Header.Skip(4).Take(2).ToBinString();
        // 分组标志 2 bit
        ret.T007 = dataString1.Substring(0, 2);
        // 原包序列计数 14bit
        ret.T008 = dataString1.Substring(2, 14);
        // 数据域长度 16 bit
        ret.T009 = Header.Skip(6).Take(2).ToBinString();
        //母线电压
        ret.TMT101 = Body.Take(2).ToBinString();
        //母线电流
        ret.TMT102 = Body.Skip(2).Take(2).ToBinString();
        // 阳极电源输出电压
        ret.TMT103 = Body.Skip(4).Take(2).ToBinString();
        //阳极电源输出电流
        ret.TMT104 = Body.Skip(6).Take(2).ToBinString();
        // 
        ret.TMT105 = Body.Skip(8).Take(2).ToBinString();
        //TMT106 贮供低压传感器2（LP2）遥测
        ret.TMT106 = Body.Skip(10).Take(2).ToBinString();
        // TMT107 
        ret.TMT107 = Body.Skip(12).Take(2).ToBinString();
        // TMT108 电磁阀SV2状态遥测
        ret.TMT108 = Body.Skip(14).Take(2).ToBinString();
        // TMT109 电磁阀SV1状态遥测
        ret.TMT109 = Body.Skip(16).Take(2).ToBinString();
        // TMT110 电磁阀SV2状态遥测
        ret.TMT110 = Body.Skip(18).Take(2).ToBinString();

        // TMT111 电磁阀SV5状态遥测
        ret.TMT111 = Body.Skip(20).Take(2).ToBinString();
        // TMT112 截止阀1状态遥测
        ret.TMT112 = Body.Skip(22).Take(1).ToBinString(8);
        // TMT113 截止阀2状态遥测
        ret.TMT113 = Body.Skip(23).Take(1).ToBinString(8);
        // TMT114 PPU待机准备标志位
        ret.TMT114 = Body.Skip(24).Take(1).ToBinString(8);
        var dataString4 = Body.Skip(25).Take(1).ToBinString(8);
        // TMT115 当前点火有效次数
        ret.TMT115 = dataString4.Substring(0, 4);
        // TMT116 PPU母线欠压保护状态
        ret.TMT116 = dataString4.Substring(4, 4);
        var dataString5 = Body.Skip(26).Take(1).ToBinString(8);
        // TMT117 PPU母线过流保护状态
        ret.TMT117 = dataString5.Substring(0, 4);
        // TMT118 阳极输出电流异常标志位
        ret.TMT118 = dataString5.Substring(4, 4);
        // TMT119 阳极输出电流超限标志位
        ret.TMT119 = Body.Skip(27).Take(3).ToBinString(24);
        // TMT120 低压区压力过高状态遥测
        ret.TMT120 = Body.Skip(30).Take(2).ToBinString();
        // TMT121 低压区压力过低状态遥测
        ret.TMT121 = Body.Skip(32).Take(2).ToBinString();
        // TMT122 PPU阳极电源开关机状态量
        ret.TMT122 = Body.Skip(34).Take(2).ToBinString();
        // TMT123 PPU阴极加热电源开关机状态量
        ret.TMT123 = Body.Skip(36).Take(2).ToBinString();
        var dataString6 = Body.Skip(38).Take(1).ToBinString(8);
        // TMT124 PPU阴极点火电源开关机状态量
        ret.TMT124 = dataString6.Substring(0, 1);
        // TMT125 触持电源开机状态
        ret.TMT125 = dataString6.Substring(1, 1);
        // TMT126 励磁电源开机状态
        ret.TMT126 = dataString6.Substring(2, 1);
        // TMT127 比例阀调压控制异常退出
        ret.TMT127 = dataString6.Substring(3, 1);
        // TMT128 阴极点火时间超时异常退出
        ret.TMT128 = dataString6.Substring(4, 1);
        // TMT129 阴极加热电流异常退出
        ret.TMT129 = dataString6.Substring(5, 1);
        // TMT130 阴极点火电压异常退出
        ret.TMT130 = dataString6.Substring(6, 1);
        // TMT131 阳极点火时间超时异常退出
        ret.TMT131 = dataString6.Substring(7, 1);
        // TMT132 阳极电压异常退出
        ret.TMT132 = Body.Skip(39).Take(1).ToBinString(8);
        // TMT133 阳极过流保护退出
        ret.TMT133 = Body.Skip(40).Take(2).ToBinString();
        // TMT134 阳极电流限流长时间维持退出
        ret.TMT134 = Body.Skip(42).Take(2).ToBinString();
        var dataString8 = Body.Skip(44).Take(1).ToBinString(8);
        // TMT135 励磁电流异常退出
        ret.TMT135 = dataString8.Substring(0, 1);
        // TMT136 PPCU电源断电退出
        ret.TMT136 = dataString8.Substring(1, 1);
        // TMT137 预留1
        ret.TMT137 = dataString8.Substring(2, 1);
        // TMT138 电推进工作模式字
        ret.TMT138 = dataString8.Substring(3, 1);
        // TMT139 工作子模式
        ret.TMT139 = dataString8.Substring(4, 1);
        // TMT140 阴极加热输出电流
        ret.TMT140 = dataString8.Substring(5, 1);
        // TMT141 阴极加热输出电压
        ret.TMT141 = dataString8.Substring(6, 1);
        // TMT142 阴极触持电流
        ret.TMT142 = dataString8.Substring(7, 1);
        var dataString9 = Body.Skip(45).Take(1).ToBinString(8);
        // TMT143 阴极触持电压
        ret.TMT143 = dataString8.Substring(0, 1);
        // TMT144 阳极电源输出电流
        ret.TMT144 = dataString8.Substring(1, 1);
        // TMT145 阳极电源输出电压
        ret.TMT145 = dataString8.Substring(2, 1);
        // TMT146 阳极励磁电流
        ret.TMT146 = dataString8.Substring(3, 1);
        // TMT147 阳极励磁电压
        ret.TMT147 = dataString8.Substring(4, 4);

        //获取时间作为单据单号
        var sj = $"{DateTime.Now:yyyyMMddHHmmss}";
        ret.ZLDH = sj;
        return ret;
    }
}
