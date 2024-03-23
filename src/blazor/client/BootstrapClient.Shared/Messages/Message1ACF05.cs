// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Shared.Extensions;
using System.Security.Cryptography;
using System;

namespace BootstrapClient.Web.Shared.Messages;

/// <summary>
/// 
/// </summary>
public class Message1ACF05 : BaseReceiveMessage
{
    private int _validLength;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="data"></param>
    /// <param name="validLength"></param>
    public Message1ACF05 (byte[] data, int validLength) : base(data)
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
        return _validLength == length + 1;
    }
    /// <summary>
    /// 
    /// </summary>
    
    public List<Cxapidqlog3v1Entity> Parse()
    {
        var items = new List<Cxapidqlog3v1Entity>();
        var gcl = "";

        int tz = Convert.ToInt16(Header.Skip(0).Take(2).ToBinString(), 2);
        var tz1 = $"{tz.ToString("X2")}";
        
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "T001",
            DX1BBS = "0xC3",
            DX1YSZ = Header.Take(2).ToBinString(),
            DX1GCZ =$"{tz1}",
        });

        var dataString = Header.Skip(2).Take(2).ToBinString();
        var t0002 = dataString.Substring(0, 3);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "T002",
            DX1BBS = "0xC3",
            // 版本号 3 bit
            DX1YSZ = dataString.Substring(0, 3)
        });
        var t0003 = dataString.Substring(3, 1);

        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "T003",
            DX1BBS = "0xC3",
            // 类型 3 bit
            DX1YSZ = dataString.Substring(3, 1)
        });
        var t0004 = dataString.Substring(4, 1);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "T004",
            DX1BBS = "0xC3",
            // 副导头标识 1 bit
            DX1YSZ = dataString.Substring(4, 1)
        });
        var t0005 = dataString.Substring(5, 7);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "T005",
            DX1BBS = "0xC3",
            // 应用过程标识（APID） 11bit 高7位
            DX1YSZ = dataString.Substring(5, 7)
        });
        var t0006 = dataString.Substring(12, 4);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "T006",
            DX1BBS = "0xC3",
            // 应用过程标识（APID） 11bit 第4位
            DX1YSZ = dataString.Substring(11, 4)
        });

        var dataString1 = Header.Skip(4).Take(2).ToBinString();
        var t0007 = dataString1.Substring(0, 2);

        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "T007",
            DX1BBS = "0xC3",
            // 分组标志 2 bit
            DX1YSZ = dataString1.Substring(0, 2)
        });
        var t0008 = dataString1.Substring(2, 14);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "T008",
            DX1BBS = "0xC3",
            // 源包序列计数 14 bit
            DX1YSZ = dataString1.Substring(2, 14)
        });

        int t0009 = Convert.ToInt32(Header.Skip(6).Take(2).ToBinString(),2);
       
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "T009",
            DX1BBS = "0xC3",
            // 数据域长度 16 bit
            DX1YSZ = Header.Skip(6).Take(2).ToBinString()
        });
        

        int TMT301 = Convert.ToInt32(Body.Take(2).ToBinString(), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT301",
            DX1BBS = "0xC3",
            // 阳极流量控制时延周期数
            DX1YSZ = Body.Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT301.ToString("X2")}",
            DX1GCZ = $"{TMT301}"
        });

        int TMT302 = Convert.ToInt32(Body.Skip(2).Take(2).ToBinString(), 2);
        if (TMT302 > 0.00001)
        {
            float gcln = (float)TMT302 / 100f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT302",
            DX1BBS = "0xC3",
            // PID动态控制误差限幅
            DX1YSZ = Body.Skip(2).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT302.ToString("X2")}",
            DX1GCZ = $"{gcl}"
        });
        int TMT303 = Convert.ToInt32(Body.Skip(4).Take(2).ToBinString(), 2);
        if (TMT303 > 0.00001)
        {
            float gcln = (float)TMT303 / 100f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }

        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT303",
            DX1BBS = "0xC3",
            // PID稳态控制误差限幅
            DX1YSZ = Body.Skip(4).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT303.ToString("X2")}",
            DX1GCZ = $"{gcl}"
        });
        int TMT304 = Convert.ToInt32(Body.Skip(6).Take(2).ToBinString(), 2);
        if (TMT304 > 0.00001)
        {
            float gcln = (float)TMT304 / 180f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT304",
            DX1BBS = "0xC3",
            // 阳极电压
            DX1YSZ = Body.Skip(6).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT304.ToString("X2")}",
            DX1GCZ = $"{gcl}"
        });

        int TMT305 =Convert.ToInt32(Body.Skip(8).Take(2).ToBinString(), 2);
        
        if (TMT305 > 0.00001)
        {          
             float gcln = (float)TMT305 / 1000f;
            gcl = $"{gcln}";
        }
        else
        {          
            gcl = $"0";
        }
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT305",
            DX1BBS = "0xC3",
            // 压传前后两拍超差门限
            DX1YSZ = Body.Skip(8).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT305.ToString("X2")}",
            DX1GCZ = gcl
        });

        int TMT306 = Convert.ToInt32(Body.Skip(10).Take(2).ToBinString(),2);        
        if (TMT306 > 0.00001)
        {
            float gcln = (float)TMT306 / 100f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }

        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT306",
            DX1BBS = "0xC3",
            // 阳极电流前后两拍的电流超差极限值
            DX1YSZ = Body.Skip(10).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT306.ToString("X2")}",
            DX1GCZ = gcl
        });
        int TMT307 = Convert.ToInt32(Body.Skip(12).Take(2).ToBinString(), 2);
        if (TMT307 > 0.00001)
        {
            float gcln = (float)TMT307 / 50f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }

        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT307",
            DX1BBS = "0xC3",
            // 比例阀开环控制电流
            DX1YSZ = Body.Skip(12).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT307.ToString("X2")}",
            DX1GCZ = gcl
        });

        int TMT308 = Convert.ToInt32(Body.Skip(14).Take(2).ToBinString(), 2);
        if (TMT308 > 0.00001)
        {
            float gcln = (float)TMT308 / 1000f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }

        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT308",
            DX1BBS = "0xC3",
            // 比例阀流量调节时间系数
            DX1YSZ = Body.Skip(14).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT308.ToString("X2")}",
            DX1GCZ = gcl
        });

        int TMT309 = Convert.ToInt32(Body.Skip(16).Take(2).ToBinString(), 2);     

        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT309",
            DX1BBS = "0xC3",
            // 压传常值故障诊断时间限
            DX1YSZ = Body.Skip(16).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT309.ToString("X2")}",
            DX1GCZ = $"{TMT309}"
        });
        int TMT310 = Convert.ToInt32(Body.Skip(18).Take(2).ToBinString(), 2);
        if (TMT310 > 0.00001)
        {
            float gcln = (float)TMT310 / 1000f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }

        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT310",
            DX1BBS = "0xC3",
            // 流量-开环控制电流标定斜率b (比例阀)
            DX1YSZ = Body.Skip(18).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT310.ToString("X2")}",
            DX1GCZ = gcl
        });
        int TMT311 = Convert.ToInt32(Body.Skip(20).Take(2).ToBinString(), 2);
        if (TMT311 > 0.00001)
        {
            float gcln = (float)TMT311 / 100f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }

        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT311",
            DX1BBS = "0xC3",
            // 流量-开环控制电流标定截距a (比例阀)
            DX1YSZ = Body.Skip(20).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT311.ToString("X2")}",
            DX1GCZ = gcl
        });
        int TMT312 = Convert.ToInt32(Body.Skip(22).Take(2).ToBinString(), 2);
        if (TMT312 > 0.00001)
        {
            float gcln = (float)TMT312 / 2000f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT312",
            DX1BBS = "0xC3",
            // 励磁电流误差阈值
            DX1YSZ = Body.Skip(22).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT312.ToString("X2")}",
            DX1GCZ = gcl
        });
        int TMT313 = Convert.ToInt32(Body.Skip(24).Take(2).ToBinString(), 2);
        if (TMT313 > 0.00001)
        {
            float gcln = (float)TMT313 / 1000f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT313",
            DX1BBS = "0xC3",
            // 阴极加热电流
            DX1YSZ = Body.Skip(24).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT313.ToString("X2")}",
            DX1GCZ = gcl
        });

        int TMT314 = Convert.ToInt32(Body.Skip(26).Take(2).ToBinString(), 2);
        if (TMT314 > 0.00001)
        {
            float gcln = (float)TMT314 / 1000f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT314",
            DX1BBS = "0xC3",
            // 比例阀开环控制电流增量值
            DX1YSZ = Body.Skip(26).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT314.ToString("X2")}",
            DX1GCZ = gcl
        });

        int TMT315 = Convert.ToInt32(Body.Skip(28).Take(2).ToBinString(), 2);
        if (TMT315 > 0.00001)
        {
            float gcln = (float)TMT315 / 100f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT315",
            DX1BBS = "0xC3",
            // 阴极加热电流系数
            DX1YSZ = Body.Skip(28).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT315.ToString("X2")}",
            DX1GCZ = gcl
        });

        int TMT316 = Convert.ToInt32(Body.Skip(30).Take(2).ToBinString(), 2);
        if (TMT316 > 0.00001)
        {
            float gcln = (float)TMT316 / 100f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT316",
            DX1BBS = "0xC3",
            // 比例阀输出控制电流与回采电流误差系数
            DX1YSZ = Body.Skip(30).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT316.ToString("X2")}",
            DX1GCZ = gcl
        });
        int TMT317 = Convert.ToInt32(Body.Skip(32).Take(2).ToBinString(), 2);
        if (TMT317 > 0.00001)
        {
            float gcln = (float)TMT317 / 100f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT317",
            DX1BBS = "0xC3",
            // 压力传感器最大测量范围
            DX1YSZ = Body.Skip(32).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT317.ToString("X2")}",
            DX1GCZ = gcl
        });
        int TMT318 = Convert.ToInt32(Body.Skip(34).Take(2).ToBinString(), 2);
        if (TMT318 > 0.00001)
        {
            float gcln = (float)TMT318 / 1000f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT318",
            DX1BBS = "0xC3",
            // 高压传感器温度补偿系数
            DX1YSZ = Body.Skip(34).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT318.ToString("X2")}",
            DX1GCZ = gcl
        });
        int TMT319 = Convert.ToInt32(Body.Skip(36).Take(2).ToBinString(), 2);
        if (TMT319 > 0.00001)
        {
            float gcln = (float)TMT319 / 1000f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT319",
            DX1BBS = "0xC3",
            // 低压传感器温度补偿系数
            DX1YSZ = Body.Skip(36).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT319.ToString("X2")}",
            DX1GCZ = gcl
        });
        int TMT320 = Convert.ToInt32(Body.Skip(38).Take(2).ToBinString(), 2);        
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT320",
            DX1BBS = "0xC3",
            // 重要数据上传间隔时间（整秒）
            DX1YSZ = Body.Skip(38).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT320.ToString("X2")}",
            DX1GCZ = $"{TMT320}"
        });
        int TMT321 = Convert.ToInt32(Body.Skip(40).Take(2).ToBinString(), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT321",
            DX1BBS = "0xC3",
            // 阳极启动时间
            DX1YSZ = Body.Skip(40).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT321.ToString("X2")}",
            DX1GCZ = $"{TMT321}"
        });
        int TMT322 = Convert.ToInt32(Body.Skip(42).Take(2).ToBinString(), 2);
        if (TMT322 > 0.00001)
        {
            float gcln = (float)TMT322 / 100f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT322",
            DX1BBS = "0xC3",
            // 励磁电流
            DX1YSZ = Body.Skip(42).Take(2).ToBinString(),
            DX1YSZ16 = $"{TMT322.ToString("X2")}",
            DX1GCZ = gcl
        });


       

        //高字节在前，浮点数IEEE754格式
        var dataString3 = Body.Skip(44).Take(4).ToBinString(32);
        var fh = dataString3.Substring(0, 1);
        if (fh == "0")
        {
            gcl = $"+";
        }
        else
        {
            gcl = $"-";
        }
        var zsw = dataString3.Substring(2, 8);
        int wsw = Convert.ToInt32(dataString3.Substring(10, 22), 2);
     

        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT323",
            DX1BBS = "0xC3",
            // 阴极点火时长上限
            DX1YSZ = Body.Skip(44).Take(4).ToBinString(32),
            DX1YSZ16 = $"{wsw.ToString("X2")}",
            DX1GCZ = gcl
        });



        //var dataString4 = Body.Skip(48).Take(4).ToBinString(32);
        //byte[] buffer;
        //float setfloatdata = 0.0f;
        //var TMT324 = $"{Convert.ToInt16(dataString4.Substring(10, 22), 2)}";
        //UInt32 ieew754 = (UInt32)((buffer[Convert.ToInt16(dataString4[3])] << 24) | (buffer[Convert.ToInt16(dataString4[2])] << 16) | (buffer[Convert.ToInt16(dataString4[1])] << 8) | buffer[Convert.ToInt16(dataString4[0])]);
        //setfloatdata = BitConverter.ToSingle(BitConverter.GetBytes(ieew754), 0);


        //items.Add(new Cxapidqlog3v1Entity()
        //{
        //    ID = "",
        //    DX1SIDN = "TMT324",
        //    DX1BBS = "0xC3",
        //    // 阳极点火时长上限
        //    DX1YSZ = Body.Skip(48).Take(4).ToBinString(32),
        //    DX1YSZ16 = TMT324 ,
        //    DX1GCZ = $"{setfloatdata}"
        //});















        var dataString5 = Body.Skip(52).Take(4).ToBinString(32);
        var TMT325 = Convert.ToUInt32(dataString5.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT325",
            DX1BBS = "0xC3",
            // 阴极激活时点火长上限
            DX1YSZ = Body.Skip(52).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT325.ToString("X2")}",
            DX1GCZ = $"{TMT325}"
        });


        var dataString6 = Body.Skip(56).Take(4).ToBinString(32);
        int TMT326 = Convert.ToInt32(dataString6.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT326",
            DX1BBS = "0xC3",
            // 推力器启动固定时长
            DX1YSZ = Body.Skip(56).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT326.ToString("X2")}",
            DX1GCZ = $"{TMT326}"
        });

      
        var dataString7 = Body.Skip(60).Take(4).ToBinString(32);
        int TMT327 = Convert.ToInt32(dataString7.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT327",
            DX1BBS = "0xC3",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(60).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT327.ToString("X2")}",
            DX1GCZ = $"{TMT327}"
        });

        var dataString8 = Body.Skip(64).Take(4).ToBinString(32);
        int TMT328 = Convert.ToInt32(dataString8.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = "",
            DX1SIDN = "TMT328",
            DX1BBS = "0xC3",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(64).Take(4).ToBinString(32),
            DX1YSZ16 = $"{ TMT328.ToString("X2") }",
            DX1GCZ = $"{ TMT328 }"
        });

        
        var dataString9 = Body.Skip(68).Take(4).ToBinString(32);
        int TMT329 = Convert.ToInt32(dataString9.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT329 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(68).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT329.ToString("X2 ")} ",
            DX1GCZ = $"{TMT329} "
        });
        var dataString10 = Body.Skip(72).Take(4).ToBinString(32);
        int TMT330 = Convert.ToInt32(dataString10.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT330 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(72).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT330.ToString("X2 ")} ",
            DX1GCZ = $"{TMT330} "
        });
        var dataString11 = Body.Skip(76).Take(4).ToBinString(32);
        int TMT331 = Convert.ToInt32(dataString11.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT331 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(76).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT331.ToString("X2 ")} ",
            DX1GCZ = $"{TMT331} "
        });
        var dataString12 = Body.Skip(80).Take(4).ToBinString(32);
        int TMT332 = Convert.ToInt32(dataString12.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT332 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(80).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT332.ToString("X2 ")} ",
            DX1GCZ = $"{TMT332} "
        });
        var dataString13 = Body.Skip(84).Take(4).ToBinString(32);
        int TMT333 = Convert.ToInt32(dataString13.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT333 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(84).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT333.ToString("X2 ")} ",
            DX1GCZ = $"{TMT333} "
        });
        var dataString14 = Body.Skip(88).Take(4).ToBinString(32);
        int TMT334 = Convert.ToInt32(dataString14.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT334 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(88).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT334.ToString("X2 ")} ",
            DX1GCZ = $"{TMT334} "
        });
        var dataString15 = Body.Skip(92).Take(4).ToBinString(32);
        int TMT335 = Convert.ToInt32(dataString15.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT335 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(92).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT335.ToString("X2 ")} ",
            DX1GCZ = $"{TMT335} "
        });
        var dataString16 = Body.Skip(96).Take(4).ToBinString(32);
        int TMT336 = Convert.ToInt32(dataString16.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT336 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(96).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT336.ToString("X2 ")} ",
            DX1GCZ = $"{TMT336} "
        });
        var dataString17 = Body.Skip(100).Take(4).ToBinString(32);
        int TMT337 = Convert.ToInt32(dataString17.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT337 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(100).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT337.ToString("X2 ")} ",
            DX1GCZ = $"{TMT337} "
        });
        var dataString18 = Body.Skip(104).Take(4).ToBinString(32);
        int TMT338 = Convert.ToInt32(dataString18.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT338 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(104).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT338.ToString("X2 ")} ",
            DX1GCZ = $"{TMT338} "
        });
        var dataString19 = Body.Skip(108).Take(4).ToBinString(32);
        int TMT339 = Convert.ToInt32(dataString19.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT339 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(108).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT339.ToString("X2 ")} ",
            DX1GCZ = $"{TMT339} "
        });
        var dataString20 = Body.Skip(112).Take(4).ToBinString(32);
        int TMT340 = Convert.ToInt32(dataString20.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT340 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(112).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT340.ToString("X2 ")} ",
            DX1GCZ = $"{TMT340} "
        });
        var dataString21 = Body.Skip(116).Take(4).ToBinString(32);
        int TMT341 = Convert.ToInt32(dataString21.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT341 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(116).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT341.ToString("X2 ")} ",
            DX1GCZ = $"{TMT341} "
        });
        var dataString22 = Body.Skip(120).Take(4).ToBinString(32);
        int TMT342 = Convert.ToInt32(dataString22.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT342 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(120).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT342.ToString("X2 ")} ",
            DX1GCZ = $"{TMT342} "
        });
        var dataString23 = Body.Skip(124).Take(4).ToBinString(32);
        int TMT343 = Convert.ToInt32(dataString23.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT343 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(124).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT343.ToString("X2 ")} ",
            DX1GCZ = $"{TMT343} "
        });
        var dataString24 = Body.Skip(128).Take(4).ToBinString(32);
        int TMT344 = Convert.ToInt32(dataString24.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT344 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(128).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT344.ToString("X2 ")} ",
            DX1GCZ = $"{TMT344} "
        });
        var dataString25 = Body.Skip(132).Take(4).ToBinString(32);
        int TMT345 = Convert.ToInt32(dataString25.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT345 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(132).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT345.ToString("X2 ")} ",
            DX1GCZ = $"{TMT345} "
        });
        var dataString26 = Body.Skip(136).Take(4).ToBinString(32);
        int TMT346 = Convert.ToInt32(dataString26.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT346 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(136).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT346.ToString("X2 ")} ",
            DX1GCZ = $"{TMT346} "
        });
        var dataString27 = Body.Skip(140).Take(4).ToBinString(32);
        int TMT347 = Convert.ToInt32(dataString27.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT347 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(140).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT347.ToString("X2 ")} ",
            DX1GCZ = $"{TMT347} "
        });
        var dataString28 = Body.Skip(144).Take(4).ToBinString(32);
        int TMT348 = Convert.ToInt32(dataString28.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT348 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(144).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT348.ToString("X2 ")} ",
            DX1GCZ = $"{TMT348} "
        });
        var dataString29 = Body.Skip(148).Take(4).ToBinString(32);
        int TMT349 = Convert.ToInt32(dataString29.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT349 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(148).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT349.ToString("X2 ")} ",
            DX1GCZ = $"{TMT349} "
        });
        var dataString30 = Body.Skip(152).Take(4).ToBinString(32);
        int TMT350 = Convert.ToInt32(dataString30.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT350 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(152).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT350.ToString("X2 ")} ",
            DX1GCZ = $"{TMT350} "
        });
        var dataString31 = Body.Skip(156).Take(4).ToBinString(32);
        int TMT351 = Convert.ToInt32(dataString31.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT351 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(156).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT351.ToString("X2 ")} ",
            DX1GCZ = $"{TMT351} "
        });
        var dataString32 = Body.Skip(160).Take(4).ToBinString(32);
        int TMT352 = Convert.ToInt32(dataString32.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT352 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(160).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT352.ToString("X2 ")} ",
            DX1GCZ = $"{TMT352} "
        });
        var dataString33 = Body.Skip(164).Take(4).ToBinString(32);
        int TMT353 = Convert.ToInt32(dataString33.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT353 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(164).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT353.ToString("X2 ")} ",
            DX1GCZ = $"{TMT353} "
        });
        var dataString34 = Body.Skip(168).Take(4).ToBinString(32);
        int TMT354 = Convert.ToInt32(dataString34.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT354 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(168).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT354.ToString("X2 ")} ",
            DX1GCZ = $"{TMT354} "
        });
        var dataString35 = Body.Skip(172).Take(4).ToBinString(32);
        int TMT355 = Convert.ToInt32(dataString35.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT355 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(172).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT355.ToString("X2 ")} ",
            DX1GCZ = $"{TMT355} "
        });
        var dataString36 = Body.Skip(176).Take(4).ToBinString(32);
        int TMT356 = Convert.ToInt32(dataString36.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT356 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(176).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT356.ToString("X2 ")} ",
            DX1GCZ = $"{TMT356} "
        });
        var dataString37 = Body.Skip(180).Take(4).ToBinString(32);
        int TMT357 = Convert.ToInt32(dataString37.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT357 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(180).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT357.ToString("X2 ")} ",
            DX1GCZ = $"{TMT357} "
        });
        var dataString38 = Body.Skip(184).Take(4).ToBinString(32);
        int TMT358 = Convert.ToInt32(dataString38.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT358 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(184).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT358.ToString("X2 ")} ",
            DX1GCZ = $"{TMT358} "
        });
        var dataString39 = Body.Skip(188).Take(4).ToBinString(32);
        int TMT359 = Convert.ToInt32(dataString39.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT359 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(188).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT359.ToString("X2 ")} ",
            DX1GCZ = $"{TMT359} "
        });
        var dataString40 = Body.Skip(192).Take(4).ToBinString(32);
        int TMT360 = Convert.ToInt32(dataString40.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT360 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(192).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT360.ToString("X2 ")} ",
            DX1GCZ = $"{TMT360} "
        });
        var dataString41 = Body.Skip(196).Take(4).ToBinString(32);
        int TMT361 = Convert.ToInt32(dataString41.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT361 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(196).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT361.ToString("X2 ")} ",
            DX1GCZ = $"{TMT361} "
        });
        var dataString42 = Body.Skip(200).Take(4).ToBinString(32);
        int TMT362 = Convert.ToInt32(dataString42.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT362 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(200).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT362.ToString("X2 ")} ",
            DX1GCZ = $"{TMT362} "
        });
        var dataString43 = Body.Skip(204).Take(4).ToBinString(32);
        int TMT363 = Convert.ToInt32(dataString43.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT363 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(204).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT363.ToString("X2 ")} ",
            DX1GCZ = $"{TMT363} "
        });
        var dataString44 = Body.Skip(208).Take(4).ToBinString(32);
        int TMT364 = Convert.ToInt32(dataString44.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT364 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(208).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT364.ToString("X2 ")} ",
            DX1GCZ = $"{TMT364} "
        });
        var dataString45 = Body.Skip(212).Take(4).ToBinString(32);
        int TMT365 = Convert.ToInt32(dataString45.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT365 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(212).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT365.ToString("X2 ")} ",
            DX1GCZ = $"{TMT365} "
        });
        var dataString46 = Body.Skip(216).Take(4).ToBinString(32);
        int TMT366 = Convert.ToInt32(dataString46.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT366 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(216).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT366.ToString("X2 ")} ",
            DX1GCZ = $"{TMT366} "
        });
        var dataString47 = Body.Skip(220).Take(4).ToBinString(32);
        int TMT367 = Convert.ToInt32(dataString47.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT367 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(220).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT367.ToString("X2 ")} ",
            DX1GCZ = $"{TMT367} "
        });
        var dataString48 = Body.Skip(224).Take(4).ToBinString(32);
        int TMT368 = Convert.ToInt32(dataString48.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT368 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(224).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT368.ToString("X2 ")} ",
            DX1GCZ = $"{TMT368} "
        });
        var dataString49 = Body.Skip(228).Take(4).ToBinString(32);
        int TMT369 = Convert.ToInt32(dataString49.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT369 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(228).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT369.ToString("X2 ")} ",
            DX1GCZ = $"{TMT369} "
        });
        var dataString50 = Body.Skip(232).Take(4).ToBinString(32);
        int TMT370 = Convert.ToInt32(dataString50.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT370 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(232).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT370.ToString("X2 ")} ",
            DX1GCZ = $"{TMT370} "
        });
        var dataString51 = Body.Skip(236).Take(4).ToBinString(32);
        int TMT371 = Convert.ToInt32(dataString51.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT371 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(236).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT371.ToString("X2 ")} ",
            DX1GCZ = $"{TMT371} "
        });
        var dataString52 = Body.Skip(240).Take(4).ToBinString(32);
        int TMT372 = Convert.ToInt32(dataString52.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT372 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(240).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT372.ToString("X2 ")} ",
            DX1GCZ = $"{TMT372} "
        });
        var dataString53 = Body.Skip(244).Take(4).ToBinString(32);
        int TMT373 = Convert.ToInt32(dataString53.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT373 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(244).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT373.ToString("X2 ")} ",
            DX1GCZ = $"{TMT373} "
        });
        var dataString54 = Body.Skip(248).Take(4).ToBinString(32);
        int TMT374 = Convert.ToInt32(dataString54.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT374 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(248).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT374.ToString("X2 ")} ",
            DX1GCZ = $"{TMT374} "
        });
        var dataString55 = Body.Skip(252).Take(4).ToBinString(32);
        int TMT375 = Convert.ToInt32(dataString55.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT375 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(252).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT375.ToString("X2 ")} ",
            DX1GCZ = $"{TMT375} "
        });
        var dataString56 = Body.Skip(256).Take(4).ToBinString(32);
        int TMT376 = Convert.ToInt32(dataString56.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT376 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(256).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT376.ToString("X2 ")} ",
            DX1GCZ = $"{TMT376} "
        });
        var dataString57 = Body.Skip(260).Take(4).ToBinString(32);
        int TMT377 = Convert.ToInt32(dataString57.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT377 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(260).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT377.ToString("X2 ")} ",
            DX1GCZ = $"{TMT377} "
        });
        var dataString58 = Body.Skip(264).Take(4).ToBinString(32);
        int TMT378 = Convert.ToInt32(dataString58.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT378 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(264).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT378.ToString("X2 ")} ",
            DX1GCZ = $"{TMT378} "
        });
        var dataString59 = Body.Skip(268).Take(4).ToBinString(32);
        int TMT379 = Convert.ToInt32(dataString59.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT379 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(268).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT379.ToString("X2 ")} ",
            DX1GCZ = $"{TMT379} "
        });
        var dataString60 = Body.Skip(272).Take(4).ToBinString(32);
        int TMT380 = Convert.ToInt32(dataString60.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT380 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(272).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT380.ToString("X2 ")} ",
            DX1GCZ = $"{TMT380} "
        });
        var dataString61 = Body.Skip(276).Take(4).ToBinString(32);
        int TMT381 = Convert.ToInt32(dataString61.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT381 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(276).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT381.ToString("X2 ")} ",
            DX1GCZ = $"{TMT381} "
        });
        var dataString62 = Body.Skip(280).Take(4).ToBinString(32);
        int TMT382 = Convert.ToInt32(dataString62.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT382 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(280).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT382.ToString("X2 ")} ",
            DX1GCZ = $"{TMT382} "
        });
        var dataString63 = Body.Skip(284).Take(4).ToBinString(32);
        int TMT383 = Convert.ToInt32(dataString63.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT383 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(284).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT383.ToString("X2 ")} ",
            DX1GCZ = $"{TMT383} "
        });
        var dataString64 = Body.Skip(288).Take(4).ToBinString(32);
        int TMT384 = Convert.ToInt32(dataString64.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT384 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(288).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT384.ToString("X2 ")} ",
            DX1GCZ = $"{TMT384} "
        });
        var dataString65 = Body.Skip(292).Take(4).ToBinString(32);
        int TMT385 = Convert.ToInt32(dataString65.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT385 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(292).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT385.ToString("X2 ")} ",
            DX1GCZ = $"{TMT385} "
        });
        var dataString66 = Body.Skip(296).Take(4).ToBinString(32);
        int TMT386 = Convert.ToInt32(dataString66.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT386 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(296).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT386.ToString("X2 ")} ",
            DX1GCZ = $"{TMT386} "
        });
        var dataString67 = Body.Skip(300).Take(4).ToBinString(32);
        int TMT387 = Convert.ToInt32(dataString67.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT387 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(300).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT387.ToString("X2 ")} ",
            DX1GCZ = $"{TMT387} "
        });
        var dataString68 = Body.Skip(304).Take(4).ToBinString(32);
        int TMT388 = Convert.ToInt32(dataString68.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT388 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(304).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT388.ToString("X2 ")} ",
            DX1GCZ = $"{TMT388} "
        });
        var dataString69 = Body.Skip(308).Take(4).ToBinString(32);
        int TMT389 = Convert.ToInt32(dataString69.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT389 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(308).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT389.ToString("X2 ")} ",
            DX1GCZ = $"{TMT389} "
        });
        var dataString70 = Body.Skip(312).Take(4).ToBinString(32);
        int TMT390 = Convert.ToInt32(dataString70.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT390 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(312).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT390.ToString("X2 ")} ",
            DX1GCZ = $"{TMT390} "
        });
        var dataString71 = Body.Skip(316).Take(4).ToBinString(32);
        int TMT391 = Convert.ToInt32(dataString71.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT391 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(316).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT391.ToString("X2 ")} ",
            DX1GCZ = $"{TMT391} "
        });
        var dataString72 = Body.Skip(320).Take(4).ToBinString(32);
        int TMT392 = Convert.ToInt32(dataString72.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT392 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(320).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT392.ToString("X2 ")} ",
            DX1GCZ = $"{TMT392} "
        });
        var dataString73 = Body.Skip(324).Take(4).ToBinString(32);
        int TMT393 = Convert.ToInt32(dataString73.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT393 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(324).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT393.ToString("X2 ")} ",
            DX1GCZ = $"{TMT393} "
        });
        var dataString74 = Body.Skip(328).Take(4).ToBinString(32);
        int TMT394 = Convert.ToInt32(dataString74.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT394 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(328).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT394.ToString("X2 ")} ",
            DX1GCZ = $"{TMT394} "
        });
        var dataString75 = Body.Skip(332).Take(4).ToBinString(32);
        int TMT395 = Convert.ToInt32(dataString75.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT395 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(332).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT395.ToString("X2 ")} ",
            DX1GCZ = $"{TMT395} "
        });
        var dataString76 = Body.Skip(336).Take(4).ToBinString(32);
        int TMT396 = Convert.ToInt32(dataString76.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT396 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(336).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT396.ToString("X2 ")} ",
            DX1GCZ = $"{TMT396} "
        });
        var dataString77 = Body.Skip(340).Take(4).ToBinString(32);
        int TMT397 = Convert.ToInt32(dataString77.Substring(10, 22), 2);
        items.Add(new Cxapidqlog3v1Entity()
        {
            ID = " ",
            DX1SIDN = "TMT397 ",
            DX1BBS = "0xC3 ",
            // 流量固定开环输出稳定时间
            DX1YSZ = Body.Skip(340).Take(4).ToBinString(32),
            DX1YSZ16 = $"{TMT397.ToString("X2 ")} ",
            DX1GCZ = $"{TMT397} "
        });
        //var dataString78 = Body.Skip(344).Take(4).ToBinString(32);
        //int TMT398 = Convert.ToInt32(dataString78.Substring(10, 22), 2);
        //items.Add(new Cxapidqlog3v1Entity()
        //{
        //    ID = " ",
        //    DX1SIDN = "TMT398 ",
        //    DX1BBS = "0xC3 ",
        //    // 流量固定开环输出稳定时间
        //    DX1YSZ = Body.Skip(344).Take(4).ToBinString(32),
        //    DX1YSZ16 = $"{TMT398.ToString("X2 ")} ",
        //    DX1GCZ = $"{TMT398} "
        //});
        //var dataString79 = Body.Skip(348).Take(4).ToBinString(32);
        //int TMT399 = Convert.ToInt32(dataString79.Substring(10, 22), 2);
        //items.Add(new Cxapidqlog3v1Entity()
        //{
        //    ID = " ",
        //    DX1SIDN = "TMT399 ",
        //    DX1BBS = "0xC3 ",
        //    // 流量固定开环输出稳定时间
        //    DX1YSZ = Body.Skip(348).Take(4).ToBinString(32),
        //    DX1YSZ16 = $"{TMT399.ToString("X2 ")} ",
        //    DX1GCZ = $"{TMT399} "
        //});

        return items;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Cxapidqlog3Entity ParseLog()
    {
        var ret = new Cxapidqlog3Entity();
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

        //阳极流量控制时延周期数
        ret.TMT301 = Body.Skip(0).Take(2).ToBinString();
        //PID动态控制误差限幅
        ret.TMT302 = Body.Skip(2).Take(2).ToBinString();
        //PID稳态控制误差限幅
        ret.TMT303 = Body.Skip(4).Take(2).ToBinString();
        //阳极电压
        ret.TMT304 = Body.Skip(6).Take(2).ToBinString();
        //压传前后两拍超差门限
        ret.TMT305 = Body.Skip(8).Take(2).ToBinString();
        //阳极电流前后两拍的电流超差极限值
        ret.TMT306 = Body.Skip(10).Take(2).ToBinString();
        //比例阀开环控制电流
        ret.TMT307 = Body.Skip(12).Take(2).ToBinString();
        //比例阀流量调节时间系数
        ret.TMT308 = Body.Skip(14).Take(2).ToBinString();
        //压传常值故障诊断时间限
        ret.TMT309 = Body.Skip(16).Take(2).ToBinString();
        //流量-开环控制电流标定斜率b (比例阀)
        ret.TMT310 = Body.Skip(18).Take(2).ToBinString();
        //流量-开环控制电流标定截距a (比例阀)
        ret.TMT311 = Body.Skip(20).Take(2).ToBinString();
        //励磁电流误差阈值
        ret.TMT312 = Body.Skip(22).Take(2).ToBinString();
        //阴极加热电流
        ret.TMT313 = Body.Skip(24).Take(2).ToBinString();
        //比例阀开环控制电流增量值
        ret.TMT314 = Body.Skip(26).Take(2).ToBinString();
        //阴极加热电流系数
        ret.TMT315 = Body.Skip(28).Take(2).ToBinString();
        //比例阀输出控制电流与回采电流误差系数
        ret.TMT316 = Body.Skip(30).Take(2).ToBinString();
        //压力传感器最大测量范围
        ret.TMT317 = Body.Skip(32).Take(2).ToBinString();
        //高压传感器温度补偿系数
        ret.TMT318 = Body.Skip(34).Take(2).ToBinString();
        //低压传感器温度补偿系数
        ret.TMT319 = Body.Skip(36).Take(2).ToBinString();
        //重要数据上传间隔时间（整秒）
        ret.TMT320 = Body.Skip(38).Take(2).ToBinString();
        //阳极启动时间
        ret.TMT321 = Body.Skip(40).Take(2).ToBinString();
        //励磁电流
        ret.TMT322 = Body.Skip(42).Take(2).ToBinString();
        //阴极点火时长上限
        ret.TMT323 = Body.Skip(46).Take(4).ToBinString(32);
        //阳极点火时长上限
        ret.TMT324 = Body.Skip(50).Take(4).ToBinString(32);
        //阴极激活时点火长上限
        ret.TMT325 = Body.Skip(54).Take(4).ToBinString(32);
        //推力器启动固定时长
        ret.TMT326 = Body.Skip(58).Take(4).ToBinString(32);
        //流量固定开环输出稳定时间
        ret.TMT327 = Body.Skip(62).Take(4).ToBinString(32);
        //阴极7.5A加热时间
        ret.TMT328 = Body.Skip(66).Take(4).ToBinString(32);
        //阴极4A激活加热时间
        ret.TMT329 = Body.Skip(70).Take(4).ToBinString(32);
        //阴极除气时间
        ret.TMT330 = Body.Skip(74).Take(4).ToBinString(32);
        //正常点火暂态点火开环时间
        ret.TMT331 = Body.Skip(78).Take(4).ToBinString(32);
        //机械调压时间
        ret.TMT332 = Body.Skip(82).Take(4).ToBinString(32);
        //点火完毕阴极除气整秒计时器
        ret.TMT333 = Body.Skip(86).Take(4).ToBinString(32);
        //PID比例常数
        ret.TMT334 = Body.Skip(90).Take(4).ToBinString(32);
        //PID积分常数
        ret.TMT335 = Body.Skip(94).Take(4).ToBinString(32);
        //PID微分常数
        ret.TMT336 = Body.Skip(98).Take(4).ToBinString(32);
        //PID流量控制死区门限
        ret.TMT337 = Body.Skip(102).Take(4).ToBinString(32);
        //ADRC观测器极点配置距离
        ret.TMT338 = Body.Skip(106).Take(4).ToBinString(32);
        //ADRC扰动补偿
        ret.TMT339 = Body.Skip(110).Take(4).ToBinString(32);
        //PID动态控制误差限幅
        ret.TMT340 = Body.Skip(114).Take(4).ToBinString(32);
        //PID稳态控制误差限幅
        ret.TMT341 = Body.Skip(118).Take(4).ToBinString(32);
        //阳极流量控制时延周期数
        ret.TMT342 = Body.Skip(122).Take(4).ToBinString(32);
        //阳极电流IIR滤波器系数a1
        ret.TMT343 = Body.Skip(126).Take(4).ToBinString(32);
        //阳极电流IIR滤波器系数a2
        ret.TMT344 = Body.Skip(130).Take(4).ToBinString(32);
        //阳极电流IIR滤波器系数a3
        ret.TMT345 = Body.Skip(134).Take(4).ToBinString(32);
        //阳极电流IIR滤波器系数a4
        ret.TMT346 = Body.Skip(138).Take(4).ToBinString(32);
        //阳极电流IIR滤波器系数a5
        ret.TMT347 = Body.Skip(142).Take(4).ToBinString(32);
        //阳极电流IIR滤波器系数a6
        ret.TMT348 = Body.Skip(146).Take(4).ToBinString(32);
        //阳极电流IIR滤波器系数a7
        ret.TMT349 = Body.Skip(150).Take(4).ToBinString(32);
        //阳极电流IIR滤波器系数a8
        ret.TMT350 = Body.Skip(154).Take(4).ToBinString(32);
        //阳极电流IIR滤波器系数a9
        ret.TMT351 = Body.Skip(158).Take(4).ToBinString(32);
        //压传 IIR滤波器系数a1
        ret.TMT352 = Body.Skip(162).Take(4).ToBinString(32);
        //压传 IIR滤波器系数a2
        ret.TMT353 = Body.Skip(166).Take(4).ToBinString(32);
        //压传 IIR滤波器系数a3
        ret.TMT354 = Body.Skip(170).Take(4).ToBinString(32);
        //压传 IIR滤波器系数a4
        ret.TMT355 = Body.Skip(174).Take(4).ToBinString(32);
        //压传 IIR滤波器系数a5
        ret.TMT356 = Body.Skip(178).Take(4).ToBinString(32);
        //压传 IIR滤波器系数a6
        ret.TMT357 = Body.Skip(182).Take(4).ToBinString(32);
        //压传 IIR滤波器系数a7
        ret.TMT358 = Body.Skip(186).Take(4).ToBinString(32);
        //压传 IIR滤波器系数a8
        ret.TMT359 = Body.Skip(190).Take(4).ToBinString(32);
        //压传 IIR滤波器系数a9
        ret.TMT360 = Body.Skip(194).Take(4).ToBinString(32);
        //比例阀IIR滤波器系数a1
        ret.TMT361 = Body.Skip(198).Take(4).ToBinString(32);
        //比例阀IIR滤波器系数a2
        ret.TMT362 = Body.Skip(202).Take(4).ToBinString(32);
        //比例阀IIR滤波器系数a3
        ret.TMT363 = Body.Skip(206).Take(4).ToBinString(32);
        //比例阀IIR滤波器系数a4
        ret.TMT364 = Body.Skip(210).Take(4).ToBinString(32);
        //比例阀IIR滤波器系数a5
        ret.TMT365 = Body.Skip(214).Take(4).ToBinString(32);
        //比例阀IIR滤波器系数a6
        ret.TMT366 = Body.Skip(218).Take(4).ToBinString(32);
        //比例阀IIR滤波器系数a7
        ret.TMT367 = Body.Skip(222).Take(4).ToBinString(32);
        //比例阀IIR滤波器系数a8
        ret.TMT368 = Body.Skip(226).Take(4).ToBinString(32);
        //比例阀IIR滤波器系数a9
        ret.TMT369 = Body.Skip(230).Take(4).ToBinString(32);
        //流量-电压标定斜率b（低压传感器）
        ret.TMT370 = Body.Skip(234).Take(4).ToBinString(32);
        //流量-电压标定截距a （低压传感器）
        ret.TMT371 = Body.Skip(238).Take(4).ToBinString(32);
        //流量-开环控制电流标定斜率b (比例阀)
        ret.TMT372 = Body.Skip(242).Take(4).ToBinString(32);
        //流量-开环控制电流标定截距a (比例阀)
        ret.TMT373 = Body.Skip(246).Take(4).ToBinString(32);
        //阳极电流-流量标定斜率b
        ret.TMT374 = Body.Skip(250).Take(4).ToBinString(32);
        //阳极电流-流量标定截距a
        ret.TMT375 = Body.Skip(254).Take(4).ToBinString(32);
        //比例阀电流采集标定斜率b
        ret.TMT376 = Body.Skip(258).Take(4).ToBinString(32);
        //比例阀电流采集标定斜率a
        ret.TMT377 = Body.Skip(262).Take(4).ToBinString(32);
        //比例阀电流设置标定斜率b
        ret.TMT378 = Body.Skip(266).Take(4).ToBinString(32);
        //比例阀电流设置标定斜率a
        ret.TMT379 = Body.Skip(270).Take(4).ToBinString(32);
        //电流维持误差门限
        ret.TMT380 = Body.Skip(274).Take(4).ToBinString(32);
        //电压维持误差门限
        ret.TMT381 = Body.Skip(278).Take(4).ToBinString(32);
        //点火成功后触持电流判读误差门限
        ret.TMT382 = Body.Skip(282).Take(4).ToBinString(32);
        //低压传感器压力采样诊断误差门限
        ret.TMT383 = Body.Skip(286).Take(4).ToBinString(32);
        //组件故障诊断系数
        ret.TMT384 = Body.Skip(290).Take(4).ToBinString(32);
        //阳极电压电流关火系数
        ret.TMT385 = Body.Skip(294).Take(4).ToBinString(32);
        //系统总功率上限
        ret.TMT386 = Body.Skip(298).Take(4).ToBinString(32);
        //阴极点火电压故障电压判据
        ret.TMT387 = Body.Skip(302).Take(4).ToBinString(32);
        //流量控制目标值
        ret.TMT388 = Body.Skip(306).Take(4).ToBinString(32);
        //阳极点火成功电流有效值
        ret.TMT389 = Body.Skip(310).Take(4).ToBinString(32);
        //阴极加热电流
        ret.TMT390 = Body.Skip(314).Take(4).ToBinString(32);
        //励磁电流
        ret.TMT391 = Body.Skip(318).Take(4).ToBinString(32);
        //阳极电压
        ret.TMT392 = Body.Skip(322).Take(4).ToBinString(32);
        //阴极冲洗流量值
        ret.TMT393 = Body.Skip(326).Take(4).ToBinString(32);
        //比例阀开环动作电流
        ret.TMT394 = Body.Skip(330).Take(4).ToBinString(32);
        //比例阀控制限幅电流
        ret.TMT395 = Body.Skip(334).Take(4).ToBinString(32);
        //阳极点火时长
        ret.TMT396 = Body.Skip(338).Take(4).ToBinString(32);
        //比例阀控制压力稳态误差系数
        ret.TMT397 = Body.Skip(342).Take(4).ToBinString(32);
        //机械减压开环动态调节时间
        ret.TMT398 = Body.Skip(346).Take(4).ToBinString(32);
        //贮供流量目标值
        ret.TMT399 = Body.Skip(350).Take(4).ToBinString(32);
        //获取时间作为单据单号
        var sj = $"{DateTime.Now:yyyyMMddHHmmss}";
        ret.ZLDH = sj;
        return ret;
    }
}
