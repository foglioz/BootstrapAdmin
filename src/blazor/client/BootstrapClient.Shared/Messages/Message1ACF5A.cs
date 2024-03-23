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
public class Message1ACF5A : BaseReceiveMessage
{
    private int _validLength;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="data"></param>
    /// <param name="validLength"></param>
    public Message1ACF5A(byte[] data, int validLength) : base(data)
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
   
    public List<Cxapidqlog1v1Entity> Parse()
    {
        var items = new List<Cxapidqlog1v1Entity>();
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "T001",
            DQBBS = "0xC0",
            DQYSZ = Header.Take(2).ToBinString()
        });
        var dataString = Header.Skip(2).Take(2).ToBinString();
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "T002",
            DQBBS = "0xC0",
            // 版本号 3 bit
            DQYSZ = dataString.Substring(0, 3)
        });
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "T003",
            DQBBS = "0xC0",
            // 类型 3 bit
            DQYSZ = dataString.Substring(3, 1)
        });
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "T004",
            DQBBS = "0xC0",
            // 副导头标识 1 bit
            DQYSZ = dataString.Substring(4, 1)
        });
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "T005",
            DQBBS = "0xC0",
            // 应用过程标识（APID） 11bit 高7位
            DQYSZ = dataString.Substring(5, 7)
        });

        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "T006",
            DQBBS = "0xC0",
            // 应用过程标识（APID） 11bit 第4位
            DQYSZ = dataString.Substring(11, 4)
        });

        var dataString1 = Header.Skip(4).Take(2).ToBinString();

        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "T007",
            DQBBS = "0xC0",
            // 分组标志 2 bit
            DQYSZ = dataString1.Substring(0, 2)
        });

        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "T008",
            DQBBS = "0xC0",
            // 分组标志 2 bit
            DQYSZ = dataString1.Substring(2, 14)
        });
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "T009",
            DQBBS = "0xC0",
            // 分组标志 2 bit
            DQYSZ = Header.Skip(6).Take(2).ToBinString()
        });


        int tmt001 = Convert.ToInt32(Body.Take(1).ToBinString(8), 2);

        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT001",
            DQBBS = "0xC0",
            // 遥测请求指令计数
            DQYSZ = Body.Take(1).ToBinString(8),
            DQYSZ16 = $"{tmt001.ToString("X2")}",
            DQGCZ = $"{tmt001}"
        });
        int tmt002 = Convert.ToInt32(Body.Skip(1).Take(1).ToBinString(8), 2);
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT002",
            DQBBS = "0xC0",
            // RS422总线正确接收指令计数
            DQYSZ16 = $"{tmt002.ToString("X2")}",
            DQGCZ = $"{tmt002}"
        });
        int tmt003 = Convert.ToInt32(Body.Skip(2).Take(1).ToBinString(8), 2);
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT003",
            DQBBS = "0xC0",
            // RS422总线错误帧计数
            DQYSZ16 = $"{tmt003.ToString("X2")}",
            DQGCZ = $"{tmt003}"
        });
        int tmt004 = Convert.ToInt32(Body.Skip(3).Take(2).ToBinString(), 2);
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT004",
            DQBBS = "0xC0",
            // 最近执行指令码
            DQYSZ16 = $"{tmt004.ToString("X2")}",
            DQGCZ = $"{tmt004}"
        });
        int tmt005 =Convert.ToInt32(Body.Skip(5).Take(2).ToBinString(), 2);
        var gcl = "";
        if (tmt005 > 0.00001)
        {          
             float gcln = (float)tmt005 / 4200f;
            gcl = $"{gcln}";
        }
        else
        {          
            gcl = $"0";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT005",
            DQBBS = "0xC0",
            // 贮供高压传感器（HP）遥测
            DQYSZ = Body.Skip(5).Take(2).ToBinString(),
            DQYSZ16 = $"{tmt005.ToString("X2")}",
            DQGCZ = gcl
        });
        int tmt006 = Convert.ToInt32(Body.Skip(7).Take(2).ToBinString(),2);        
        if (tmt006 > 0.00001)
        {
            float gcln = (float)tmt006 / 1300f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }

        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT006",
            DQBBS = "0xC0",
            // 贮供低压传感器2（LP2）遥测
            DQYSZ = Body.Skip(7).Take(2).ToBinString(),
            DQYSZ16 = $"{tmt006.ToString("X2")}",
            DQGCZ = gcl
        });

        var dataString2 = Body.Skip(9).Take(1).ToBinString(8);
        var tmt007 = dataString2.Substring(0, 2);
        
        if (tmt007 == "01")
        {           
            gcl = $"关";
        }
        else if (tmt007 == "10")
        {            
            gcl = $"开";
        }
        else
        {
            gcl = $"异常";
        }

        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT007",
            DQBBS = "0xC0",
            // 电磁阀SV1状态遥测
            DQYSZ = dataString2.Substring(0, 2),
            DQYSZ16 = $"{Convert.ToInt16(dataString2.Substring(0, 2),2).ToString("X2")}",
            DQGCZ = gcl
        });


        var tmt008 = dataString2.Substring(2, 2);

        if (tmt008 == "01")
        {           
            gcl = $"关";
        }
        else if (tmt008 == "10")
        {
            
            gcl = $"开";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT008",
            DQBBS = "0xC0",
            // 电磁阀SV2状态遥测
            DQYSZ = dataString2.Substring(2, 2),
            DQYSZ16 = $"{Convert.ToInt16(dataString2.Substring(2, 2), 2).ToString("X2")}",
            DQGCZ = gcl
        });
               

        var tmt009_2 =  dataString2.Substring(4, 2) ;
        if (tmt009_2 == "01")
        {            
            gcl = $"关";
        }
        else if(tmt009_2 == "10")
        {            
            gcl = $"开";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT009",
            DQBBS = "0xC0",
            // 电磁阀SV1状态遥测
            DQYSZ = dataString2.Substring(4, 2),
            DQYSZ16 = $"{Convert.ToInt16(dataString2.Substring(4, 2), 2).ToString("X2")}",
            DQGCZ = gcl
        });
        
        

        var tmt010_2 = dataString2.Substring(6, 2);
        if (tmt010_2 == "01")
        {            
            gcl = $"关";
        }
        else if (tmt010_2 == "10")
        {            
            gcl = $"开";
        }
        else if (tmt010_2 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT010",
            DQBBS = "0xC0",
            // 电磁阀SV2状态遥测
            DQYSZ = dataString2.Substring(6, 2),
            DQYSZ16 = $"{Convert.ToInt16(dataString2.Substring(6, 2), 2).ToString("X2")}",
            DQGCZ = gcl
        });



        var dataString3 = Body.Skip(10).Take(1).ToBinString(8);
        var tmt011 = dataString3.Substring(0, 2);
        
        if (tmt011 == "01")
        {
            gcl = $"关";
        }
        else if (tmt011 == "10")
        {
            gcl = $"开";
        }
        else if (tmt011 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT011",
            DQBBS = "0xC0",
            // 电磁阀SV5状态遥测
            DQYSZ = dataString3.Substring(0, 2),
            DQYSZ16 = $"{Convert.ToInt16(dataString3.Substring(0, 2), 2).ToString("X2")}",
            DQGCZ = gcl
        });
        var tmt012 = dataString3.Substring(2, 2);
        var tmt012_16 = $"{Convert.ToInt16(dataString3.Substring(2, 2), 2).ToString("X2")}";
        if (tmt012 == "01")
        {
            gcl = $"关";
        }
        else if (tmt012 == "10")
        {
            gcl = $"开";
        }
        else if (tmt012 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }

        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT012",
            DQBBS = "0xC0",
            // 截止阀1状态遥测
            DQYSZ = dataString3.Substring(2, 2),
            DQYSZ16 =  tmt012_16 ,
            DQGCZ = gcl
        });
         var tmt013 = dataString3.Substring(4, 2);
        var tmt013_16 = $"{Convert.ToInt16(dataString3.Substring(4, 2), 2).ToString("X2")}";
        if (tmt013 == "01")
        {
            gcl = $"关";
        }
        else if (tmt013 == "10")
        {
            gcl = $"开";
        }
        else if (tmt013 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT013",
            DQBBS = "0xC0",
            // 截止阀2状态遥测
            DQYSZ = dataString3.Substring(4, 2),
            DQYSZ16 =  tmt013_16 ,
            DQGCZ = gcl
        });
        var tmt014 = dataString3.Substring(6, 2);
        var tmt014_16 = $"{Convert.ToInt16(dataString3.Substring(6, 2), 2).ToString("X2")}";
        if (tmt014 == "01")
        {
            gcl = $"关";
        }
        else if (tmt014 == "10")
        {
            gcl = $"开";
        }
        else if (tmt014 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT014",
            DQBBS = "0xC0",
            // PPU待机准备标志位
            DQYSZ = dataString3.Substring(6, 2),
            DQYSZ16 =  tmt014_16 ,
            DQGCZ = gcl
        });
         
        var tmt015 = $"{Convert.ToInt32(Body.Skip(11).Take(1).ToBinString(8), 2)}";
        int tmt015_16 = Convert.ToInt32(tmt015);
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT015",
            DQBBS = "0xC0",
            // 当前点火有效次数
            DQYSZ = Body.Skip(11).Take(1).ToBinString(8),
            DQYSZ16 = $"{tmt015_16.ToString("X2")}",
            DQGCZ = tmt015
        });
        var dataString4 = Body.Skip(12).Take(1).ToBinString(8);
        var tmt016 = dataString4.Substring(0, 1);
        var tmt016_16 = $"{Convert.ToInt16(dataString4.Substring(0, 1), 2).ToString("X")}";
        if (tmt016 == "1")
        {
            gcl = $"异常";
        }
        else if (tmt016 == "0")
        {
            gcl = $"正常";
        }        
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT016",
            DQBBS = "0xC0",
            // TMT016 PPU母线欠压保护状态
            DQYSZ = dataString4.Substring(0, 1),
            DQYSZ16 = tmt016_16,
            DQGCZ = gcl
        });
        var tmt017 = dataString4.Substring(1, 1);
        var tmt017_16 = $"{Convert.ToInt16(dataString4.Substring(1, 1), 2).ToString("X")}";
        if (tmt017 == "1")
        {
            gcl = $"异常";
        }
        else if (tmt017 == "0")
        {
            gcl = $"正常";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT017",
            DQBBS = "0xC0",
            // TMT017 PPU母线过流保护状态
            DQYSZ = dataString4.Substring(1, 1),
            DQYSZ16 =  tmt017_16 ,
            DQGCZ = gcl
        });
        var tmt018 = dataString4.Substring(2, 1);
        var tmt018_16 = $"{Convert.ToInt16(dataString4.Substring(2, 1), 2).ToString("X")}";
        if (tmt018 == "1")
        {
            gcl = $"异常";
        }
        else if (tmt018 == "0")
        {
            gcl = $"正常";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT018",
            DQBBS = "0xC0",
            // TMT018 阳极输出电流异常标志位
            DQYSZ = dataString4.Substring(2, 1),
            DQYSZ16 =  tmt018_16 ,
            DQGCZ = gcl
        });
        var tmt019 = dataString4.Substring(3, 1);
        var tmt019_16 = $"{Convert.ToInt16(dataString4.Substring(3, 1), 2).ToString("X")}";
        if (tmt019 == "1")
        {
            gcl = $"异常";
        }
        else if (tmt019 == "0")
        {
            gcl = $"正常";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT019",
            DQBBS = "0xC0",
            // TMT019 阳极输出电流超限标志位
            DQYSZ = dataString4.Substring(3, 1),
            DQYSZ16 = tmt019_16 ,
            DQGCZ = gcl
        });
        var tmt020 = dataString4.Substring(4, 2);
        var tmt020_16 = $"{Convert.ToInt16(dataString4.Substring(4, 2), 2).ToString("X2")}";
        if (tmt020 == "01")
        {
            gcl = $"异常";
        }
        else if (tmt020 == "10")
        {
            gcl = $"正常";
        }
        else if (tmt020 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT020",
            DQBBS = "0xC0",
            // TMT020 低压区压力过高状态遥测
            DQYSZ = dataString4.Substring(4, 2),
            DQYSZ16 =  tmt020_16 ,
            DQGCZ = gcl
        });
        var tmt021 = dataString4.Substring(6, 2);
        var tmt021_16 = $"{Convert.ToInt16(dataString4.Substring(6, 2), 2).ToString("X2")}";
        if (tmt021 == "01")
        {
            gcl = $"异常";
        }
        else if (tmt021 == "10")
        {
            gcl = $"正常";
        }
        else if (tmt021 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT021",
            DQBBS = "0xC0",
            // TMT021 低压区压力过低状态遥测
            DQYSZ = dataString4.Substring(6, 2),
            DQYSZ16 =  tmt021_16 ,
            DQGCZ = gcl
        });

        var dataString5 = Body.Skip(13).Take(1).ToBinString(8);
        var tmt022 = dataString5.Substring(0, 2);
        var tmt022_16 = $"{Convert.ToInt16(dataString5.Substring(0, 2), 2).ToString("X2")}";
        if (tmt022 == "01")
        {
            gcl = $"关";
        }
        else if (tmt022 == "10")
        {
            gcl = $"开";
        }
        else if (tmt022 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT022",
            DQBBS = "0xC0",
            // TMT022 PPU阳极电源开关机状态量
            DQYSZ = dataString5.Substring(0, 2),
            DQYSZ16 =  tmt022_16 ,
            DQGCZ = gcl
        });
        var tmt023 = dataString5.Substring(2, 2);
        var tmt023_16 = $"{Convert.ToInt16(dataString5.Substring(2, 2), 2).ToString("X2")}";
        if (tmt023 == "01")
        {
            gcl = $"关";
        }
        else if (tmt023 == "10")
        {
            gcl = $"开";
        }
        else if (tmt023 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT023",
            DQBBS = "0xC0",
            // TMT023 PPU阴极加热电源开关机状态量
            DQYSZ = dataString5.Substring(2, 2),
            DQYSZ16 =  tmt023_16 ,
            DQGCZ = gcl
        });
        var tmt024 = dataString5.Substring(4, 2);
        var tmt024_16 = $"{Convert.ToInt16(dataString5.Substring(4, 2), 2).ToString("X2")}";
        if (tmt024 == "01")
        {
            gcl = $"关";
        }
        else if (tmt024 == "10")
        {
            gcl = $"开";
        }
        else if (tmt024 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT024",
            DQBBS = "0xC0",
            // TMT024 PPU阴极点火电源开关机状态量
            DQYSZ = dataString5.Substring(4, 2),
            DQYSZ16 =  tmt024_16 ,
            DQGCZ = gcl
        });
        var tmt025 = dataString5.Substring(6, 2);
        var tmt025_16 = $"{Convert.ToInt16(dataString5.Substring(6, 2), 2).ToString("X2")}";
        if (tmt025 == "01")
        {
            gcl = $"关";
        }
        else if (tmt025 == "10")
        {
            gcl = $"开";
        }
        else if (tmt025 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT025",
            DQBBS = "0xC0",
            // TMT025 触持电源开机状态
            DQYSZ = dataString5.Substring(6, 2),
            DQYSZ16 =  tmt025_16 ,
            DQGCZ = gcl
        });
        var dataString6 = Body.Skip(14).Take(1).ToBinString(8);
        var tmt026 = dataString6.Substring(0, 2);
        var tmt026_16 = $"{Convert.ToInt16(dataString6.Substring(0, 2), 2).ToString("X2")}"; 
        if (tmt026 == "01")
        {
            gcl = $"关";
        }
        else if (tmt026 == "10")
        {
            gcl = $"开";
        }
        else if (tmt026 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT026",
            DQBBS = "0xC0",
            // TMT026 励磁电源开机状态
            DQYSZ = dataString6.Substring(0, 2),
            DQYSZ16 =  tmt026_16 ,
            DQGCZ = gcl
        });
        var tmt027 = dataString6.Substring(2, 2);
        var tmt027_16 = $"{Convert.ToInt16(dataString6.Substring(2, 2), 2).ToString("X2")}";
        if (tmt027 == "01")
        {
            gcl = $"正常";
        }
        else if (tmt027 == "10")
        {
            gcl = $"异常";
        }
        else if (tmt027 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT027",
            DQBBS = "0xC0",
            // TMT027 比例阀调压控制异常退出
            DQYSZ = dataString6.Substring(2, 2),
            DQYSZ16 =  tmt027_16 ,
            DQGCZ = gcl
        });
        var tmt028 = dataString6.Substring(4, 2);
        var tmt028_16 = $"{Convert.ToInt16(dataString6.Substring(4, 2), 2).ToString("X2")}";
        if (tmt028 == "01")
        {
            gcl = $"正常";
        }
        else if (tmt028 == "10")
        {
            gcl = $"异常";
        }
        else if (tmt028 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT028",
            DQBBS = "0xC0",
            // TMT028 阴极点火时间超时异常退出
            DQYSZ = dataString6.Substring(4, 2),
            DQYSZ16 =  tmt028_16 ,
            DQGCZ = gcl
        });
        var tmt029 = dataString6.Substring(6, 2);
        var tmt029_16 = $"{Convert.ToInt16(dataString6.Substring(6, 2), 2).ToString("X2")}";
        if (tmt029 == "01")
        {
            gcl = $"正常";
        }
        else if (tmt029 == "10")
        {
            gcl = $"异常";
        }
        else if (tmt029 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT029",
            DQBBS = "0xC0",
            // TMT029 阴极加热电流异常退出
            DQYSZ = dataString6.Substring(6, 2),
            DQYSZ16 =  tmt029_16 ,
            DQGCZ = gcl
        });
        var dataString7 = Body.Skip(15).Take(1).ToBinString(8);
        var tmt030 = dataString7.Substring(0, 2);
        var tmt030_16 = $"{Convert.ToInt16(dataString7.Substring(0, 2), 2).ToString("X2")}";
        if (tmt030 == "01")
        {
            gcl = $"正常";
        }
        else if (tmt030 == "10")
        {
            gcl = $"异常";
        }
        else if (tmt030 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT030",
            DQBBS = "0xC0",
            // TMT030 阴极点火电压异常退出
            DQYSZ = dataString7.Substring(0, 2),
            DQYSZ16 =  tmt030_16 ,
            DQGCZ = gcl
        });
        var tmt031 = dataString7.Substring(2, 2);
        var tmt031_16 = $"{Convert.ToInt16(dataString7.Substring(2, 2), 2).ToString("X2")}";
        if (tmt031 == "01")
        {
            gcl = $"正常";
        }
        else if (tmt031 == "10")
        {
            gcl = $"异常";
        }
        else if (tmt031 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT031",
            DQBBS = "0xC0",
            // TMT031 阳极点火时间超时异常退出
            DQYSZ = dataString7.Substring(2, 2),
            DQYSZ16 =  tmt031_16 ,
            DQGCZ = gcl
        });
        var tmt032 = dataString7.Substring(4, 2);
        var tmt032_16 = $"{Convert.ToInt16(dataString7.Substring(4, 2), 2).ToString("X2")}";
        if (tmt032 == "01")
        {
            gcl = $"正常";
        }
        else if (tmt032 == "10")
        {
            gcl = $"异常";
        }
        else if (tmt032 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT032",
            DQBBS = "0xC0",
            // TMT032 阳极电压异常退出
            DQYSZ = dataString7.Substring(4, 2),
            DQYSZ16 =  tmt032_16 ,
            DQGCZ = gcl
        });
        var tmt033 = dataString7.Substring(6, 2);
        var tmt033_16 = $"{Convert.ToInt16(dataString7.Substring(6, 2), 2).ToString("X2")}";
        if (tmt033 == "01")
        {
            gcl = $"正常";
        }
        else if (tmt033 == "10")
        {
            gcl = $"异常";
        }
        else if (tmt033 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT033",
            DQBBS = "0xC0",
            // TMT033 阳极过流保护退出
            DQYSZ = dataString7.Substring(6, 2),
            DQYSZ16 =  tmt033_16 ,
            DQGCZ = gcl
        });
        var dataString8 = Body.Skip(16).Take(1).ToBinString(8);
        var tmt034 = dataString8.Substring(0, 2);
        var tmt034_16 = $"{Convert.ToInt16(dataString8.Substring(0, 2), 2).ToString("X2")}";
        if (tmt034 == "01")
        {
            gcl = $"正常";
        }
        else if (tmt034 == "10")
        {
            gcl = $"异常";
        }
        else if (tmt034 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT034",
            DQBBS = "0xC0",
            // TMT034 阳极电流限流长时间维持退出
            DQYSZ = dataString8.Substring(0, 2),
            DQYSZ16 =  tmt034_16 ,
            DQGCZ = gcl
        });
        var tmt035 = dataString8.Substring(2, 2);
        var tmt035_16 = $"{Convert.ToInt16(dataString8.Substring(2, 2), 2).ToString("X2")}";
        if (tmt035 == "01")
        {
            gcl = $"正常";
        }
        else if (tmt035 == "10")
        {
            gcl = $"异常";
        }
        else if (tmt035 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT035",
            DQBBS = "0xC0",
            // TMT035 励磁电流异常退出
            DQYSZ = dataString8.Substring(2, 2),
            DQYSZ16 =  tmt035_16 ,
            DQGCZ = gcl
        });
        var tmt036 = dataString8.Substring(4, 2);
        var tmt036_16 = $"{Convert.ToInt16(dataString8.Substring(4, 2), 2).ToString("X2")}";
        if (tmt036 == "01")
        {
            gcl = $"正常";
        }
        else if (tmt036 == "10")
        {
            gcl = $"异常";
        }
        else if (tmt036 == "00")
        {
            gcl = $"未用";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT036",
            DQBBS = "0xC0",
            // TMT036 PPCU电源断电退出
            DQYSZ = dataString8.Substring(4, 2),
            DQYSZ16 =  tmt036_16 ,
            DQGCZ = gcl
        });
        var tmt037 = dataString8.Substring(6, 2);
        var tmt037_16 = $"{Convert.ToInt16(dataString8.Substring(6, 2), 2).ToString("X2")}";
        if (tmt037 == "01")
        {
            gcl = $"正常";
        }
        else if (tmt037 == "10")
        {
            gcl = $"异常";
        }
        else if (tmt037 == "00")
        {
            gcl = $"预留1";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT037",
            DQBBS = "0xC0",
            // TMT037 预留1
            DQYSZ = dataString8.Substring(6, 2),
            DQYSZ16 =  tmt037_16 ,
            DQGCZ = gcl
        });
        var tmt038 = $"{Convert.ToInt16(Body.Skip(17).Take(1).ToBinString(8), 2).ToString("X2")}";
        
        if (tmt038 == "11")
        {
            gcl = $"首次阴极加热预处理";
        }
        else if (tmt038 == "22")
        {
            gcl = $"首次在轨阴阳极除气";
        }
        else if (tmt038 == "33")
        {
            gcl = $"正常点火模式";
        }
        else if (tmt038 == "77")
        {
            gcl = $"待机模式";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT038",
            DQBBS = "0xC0",
            // TMT038 电推进工作模式字
            DQYSZ = Body.Skip(17).Take(1).ToBinString(8),
            DQYSZ16 = tmt038,
            DQGCZ = gcl
        });
        var tmt039 = $"{Convert.ToInt16(Body.Skip(18).Take(1).ToBinString(8), 2).ToString("X2")}";      
        
        if (tmt039 == "90")
        {
            gcl = $"下游供气管路放气";
        }
        else if (tmt039 == "91")
        {
            gcl = $"贮供流量调节阶段";
        }
        else if (tmt039 == "92")
        {
            gcl = $"推力器阴极7.5A/4A加热与阴极暂态点火阶段";
        }
        else if (tmt039 == "93")
        {
            gcl = $"推力器阳极暂态点火阶段";
        }
        else if (tmt039 == "94")
        {
            gcl = $"推力器阳极稳态点火，产生推力阶段";
        }
        else if (tmt039 == "96")
        {
            gcl = $"除气稳态";
        }
        else if (tmt039 == "9F")
        {
            gcl = $"推力器电源与控制阀关闭和点火退出阶段";
        }
        else if (tmt039 == "FF")
        {
            gcl = $"待机模式";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT039",
            DQBBS = "0xC0",
            // TMT039 工作子模式
            DQYSZ = Body.Skip(18).Take(1).ToBinString(8),
            DQYSZ16 = tmt039,
            DQGCZ = gcl
        });
        int tmt040 = Convert.ToInt32(Body.Skip(19).Take(2).ToBinString(), 2);
        
        if (tmt040 > 0.00001)
        {
            float gcln = (float)tmt040 / 1000f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }

        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT040",
            DQBBS = "0xC0",
            // TMT040 阴极加热输出电流
            DQYSZ = Body.Skip(19).Take(2).ToBinString(),
            DQYSZ16 = $"{Convert.ToInt16(Body.Skip(19).Take(2).ToBinString(), 2).ToString("X2")}"    ,
            DQGCZ = gcl
        });
        int tmt041 = Convert.ToInt32(Body.Skip(21).Take(2).ToBinString(), 2);
        if (tmt041 > 0.00001)
        {
            float gcln = (float)tmt041 / 180f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT041",
            DQBBS = "0xC0",
            // TMT041 阴极加热输出电压
            DQYSZ = Body.Skip(21).Take(2).ToBinString(),
            DQYSZ16 = $"{Convert.ToInt16(Body.Skip(21).Take(2).ToBinString(), 2).ToString("X2")}",
            DQGCZ = gcl
        });
        int tmt042 = Convert.ToInt32(Body.Skip(23).Take(2).ToBinString(), 2);
        if (tmt042 > 0.00001)
        {
            float gcln = (float)tmt042 / 1000f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }

        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT042",
            DQBBS = "0xC0",
            // TMT042 阴极触持电流
            DQYSZ = Body.Skip(23).Take(2).ToBinString(),
            DQYSZ16 = $"{Convert.ToInt16(Body.Skip(23).Take(2).ToBinString(), 2).ToString("X2")}",
            DQGCZ = gcl
        });
        int tmt043 = Convert.ToInt32(Body.Skip(25).Take(2).ToBinString(), 2);
        if (tmt043 > 0.00001)
        {
            float gcln = (float)tmt043 / 180f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT043",
            DQBBS = "0xC0",
            //TMT043 阴极触持电压
            DQYSZ = Body.Skip(25).Take(2).ToBinString(),
            DQYSZ16 = $"{Convert.ToInt16(Body.Skip(25).Take(2).ToBinString(), 2).ToString("X2")}",
            DQGCZ = gcl
        });
        int tmt044 = Convert.ToInt32(Body.Skip(27).Take(2).ToBinString(), 2);
        if (tmt044 > 0.00001)
        {
            float gcln = (float)tmt044 / 1000f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }

        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT044",
            DQBBS = "0xC0",
            //TMT044 阳极电源输出电流
            DQYSZ = Body.Skip(27).Take(2).ToBinString(),
            DQYSZ16 = $"{Convert.ToInt16(Body.Skip(27).Take(2).ToBinString(), 2).ToString("X2")}",
            DQGCZ = gcl
        });
        int tmt045 = Convert.ToInt32(Body.Skip(29).Take(2).ToBinString(), 2);
        if (tmt045 > 0.00001)
        {
            float gcln = (float)tmt045 / 180f;
            gcl = $"{gcln}";
        }
        else
        {

            gcl = $"0";


        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT045",
            DQBBS = "0xC0",
            //TMT045 阳极电源输出电压
            DQYSZ = Body.Skip(29).Take(2).ToBinString(),
            DQYSZ16 = $"{Convert.ToInt16(Body.Skip(29).Take(2).ToBinString(), 2).ToString("X2")}",
            DQGCZ = gcl
        });
        int tmt046 = Convert.ToInt32(Body.Skip(31).Take(2).ToBinString(), 2);
        if (tmt046 > 0.00001)
        {
            float gcln = (float)tmt046 / 1000f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT046",
            DQBBS = "0xC0",
            // TMT046 阳极励磁电流
            DQYSZ = Body.Skip(31).Take(2).ToBinString(),
            DQYSZ16 = $"{Convert.ToInt16(Body.Skip(31).Take(2).ToBinString(), 2).ToString("X2")}",
            DQGCZ = gcl
        });
        int tmt047 = Convert.ToInt32(Body.Skip(33).Take(2).ToBinString(), 2);
        if (tmt047 > 0.00001)
        {
            float gcln = (float)tmt047 / 180f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT047",
            DQBBS = "0xC0",
            //TMT047 阳极励磁电压
            DQYSZ = Body.Skip(33).Take(2).ToBinString(),
            DQYSZ16 = $"{Convert.ToInt16(Body.Skip(33).Take(2).ToBinString(), 2).ToString("X2")}",
            DQGCZ = gcl
        });
        int tmt048 = Convert.ToInt32(Body.Skip(35).Take(2).ToBinString(), 2) ;         
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT048",
            DQBBS = "0xC0",
            //TMT048 本次阳极点火时长
            DQYSZ = Body.Skip(35).Take(2).ToBinString(),
            DQYSZ16 = $"{Convert.ToInt16(Body.Skip(35).Take(2).ToBinString(), 2).ToString("X2")}",
            DQGCZ = $"{tmt048}"
        });
        int tmt049 = Convert.ToInt32(Body.Skip(37).Take(2).ToBinString(), 2);
        if (tmt049 > 0.00001)
        {
            float gcln = (float)tmt049 / 300f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT049",
            DQBBS = "0xC0",
            //TMT049 比例阀回采控制电流
            DQYSZ = Body.Skip(37).Take(2).ToBinString(),
            DQYSZ16 = $"{Convert.ToInt16(Body.Skip(37).Take(2).ToBinString(), 2).ToString("X2")}",
            DQGCZ = gcl
        });

        int tmt050 = Convert.ToInt32(Body.Skip(39).Take(2).ToBinString(), 2);
        if (tmt050 > 0.00001)
        {
            float gcln = (float)tmt050 / 6500f;
            gcl = $"{gcln}";
        }
        else
        {
            gcl = $"0";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT050",
            DQBBS = "0xC0",
            //TMT050 比例阀/稳压器控制误差
            DQYSZ = Body.Skip(39).Take(2).ToBinString(),
            DQYSZ16 = $"{Convert.ToInt16(Body.Skip(39).Take(2).ToBinString(), 2).ToString("X2")}",
            DQGCZ = gcl
        });
        int tmt051 = Convert.ToInt32(Body.Skip(41).Take(4).ToBinString(32), 2);
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT051",
            DQBBS = "0xC0",
            //TMT051 推力器点火累计时长
            DQYSZ = Body.Skip(41).Take(4).ToBinString(32),
            DQYSZ16 = $"{Convert.ToInt16(Body.Skip(41).Take(4).ToBinString(32), 2).ToString("X2")}",
            DQGCZ = $"{tmt051 }"
        });
        var dataString9 = Body.Skip(45).Take(1).ToBinString(8);
        var tmt052 = dataString9.Substring(0, 2);
        var tmt052_16 = $"{Convert.ToInt16(dataString9.Substring(0, 2), 2).ToString("X2")}";
        if (tmt052 == "00")
        {
            gcl = $"压传";
        }
        else if (tmt052 == "01")
        {
            gcl = $"阳极电流";
        }
        else if (tmt052 == "10")
        {
            gcl = $"双极减压";
        }
        else
        {
            gcl = $"异常";
        }

        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT052",
            DQBBS = "0xC0",
            //TMT052 流量控制模式
            DQYSZ = dataString9.Substring(0, 2),
            DQYSZ16 =  tmt052_16 ,
            DQGCZ = gcl
        });

        var tmt053 = dataString9.Substring(2, 2);
        var tmt053_16 = $"{Convert.ToInt16(dataString9.Substring(2, 2), 2).ToString("X2")}";
        if (tmt053 == "01")
        {
            gcl = $"PID";
        }
        else if (tmt053 == "00")
        {
            gcl = $"ADRC";
        }        
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT053",
            DQBBS = "0xC0",
            //TMT053 控制策略类型
            DQYSZ = dataString9.Substring(2, 2),
            DQYSZ16 =   tmt053_16 ,
            DQGCZ = gcl
        });
        var tmt054 = dataString9.Substring(4, 2);
        var tmt054_16 = $"{Convert.ToInt16(dataString9.Substring(4, 2), 2).ToString("X2")}";
        if (tmt054 == "01")
        {
            gcl = $"自锁阀1";
        }
        else if (tmt054 == "10")
        {
            gcl = $"自锁阀2";
        }
        else
        {
            gcl = $"异常";
        }

        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT054",
            DQBBS = "0xC0",
            //TMT054 自锁阀序号
            DQYSZ = dataString9.Substring(4, 2),
            DQYSZ16 =  tmt054_16 ,
            DQGCZ = gcl
        });
        var tmt055 = dataString9.Substring(6, 1);
        var tmt055_16 = $"{Convert.ToInt16(dataString9.Substring(6, 1), 2).ToString("X")}";
        if (tmt055 == "0")
        {
            gcl = $"是";
        }
        else if (tmt055 == "1")
        {
            gcl = $"否";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT055",
            DQBBS = "0xC0",
            //TMT055 阴极加热电源电流有效性标志
            DQYSZ = dataString9.Substring(6, 1),
            DQYSZ16 =  tmt055_16 ,
            DQGCZ = gcl
        });
        var tmt056 = dataString9.Substring(7, 1);
        var tmt056_16 = $"{Convert.ToInt16(dataString9.Substring(7, 1), 2).ToString("X")}";
        if (tmt056 == "0")
        {
            gcl = $"是";
        }
        else if (tmt056 == "1")
        {
            gcl = $"否";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT056",
            DQBBS = "0xC0",
            //TMT056 阳极电源有效性标志
            DQYSZ = dataString9.Substring(7, 1),
            DQYSZ16 =  tmt056_16 ,
            DQGCZ = gcl
        });
        var dataString10 = Body.Skip(46).Take(1).ToBinString(8);
        var tmt057 = dataString10.Substring(0, 2);
        var tmt057_16 = $"{Convert.ToInt16(dataString10.Substring(0, 2), 2).ToString("X2")}";
        if (tmt057 == "01")
        {
            gcl = $"关";
        }
        else if (tmt057 == "10")
        {
            gcl = $"开";
        }
        else
        {
            gcl = $"异常";
        }

        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT057",
            DQBBS = "0xC0",
            //TMT057 比例阀加电状态遥测
            DQYSZ = dataString10.Substring(0, 2),
            DQYSZ16 =  tmt057_16 ,
            DQGCZ = gcl
        });
        var tmt058 = dataString10.Substring(2, 1);
        var tmt058_16 = $"{Convert.ToInt16(dataString10.Substring(2, 1), 2).ToString("X")}";
        if (tmt058 == "0")
        {
            gcl = $"是";
        }
        else if (tmt058 == "1")
        {
            gcl = $"否";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT058",
            DQBBS = "0xC0",
            //TMT058 比例阀加电状态遥测
            DQYSZ = dataString10.Substring(2, 1),
            DQYSZ16 =  tmt058_16 ,
            DQGCZ = gcl
        });
        var tmt059 = dataString10.Substring(3, 1);
        var tmt059_16 = $"{Convert.ToInt16(dataString10.Substring(3, 1), 2).ToString("X")}";
        if (tmt059 == "0")
        {
            gcl = $"是";
        }
        else if (tmt059 == "1")
        {
            gcl = $"否";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT059",
            DQBBS = "0xC0",
            //TMT059 点火电源电压有效性标志
            DQYSZ = dataString10.Substring(3, 1),
            DQYSZ16 =  tmt059_16 ,
            DQGCZ = gcl
        });
        var tmt060 = dataString10.Substring(4, 1);
        var tmt060_16 = $"{Convert.ToInt16(dataString10.Substring(4, 1), 2).ToString("X")}";
        if (tmt060 == "0")
        {
            gcl = $"是";
        }
        else if (tmt060 == "1")
        {
            gcl = $"否";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT060",
            DQBBS = "0xC0",
            //TMT060 励磁电源电流有效性标志
            DQYSZ = dataString10.Substring(4, 1),
            DQYSZ16 =  tmt060_16 ,
            DQGCZ = gcl
        });
        var tmt061 = dataString10.Substring(5, 1);
        var tmt061_16 = $"{Convert.ToInt16(dataString10.Substring(5, 1), 2).ToString("X")}";
        if (tmt061 == "0")
        {
            gcl = $"是";
        }
        else if (tmt061 == "1")
        {
            gcl = $"否";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT061",
            DQBBS = "0xC0",
            //TMT061 电源可用性标志
            DQYSZ = dataString10.Substring(5, 1),
            DQYSZ16 =  tmt061_16 ,
            DQGCZ = gcl
        });
        var tmt062 = dataString10.Substring(6, 2);
        var tmt062_16 = $"{Convert.ToInt16(dataString10.Substring(6, 2), 2).ToString("X2")}";
        if (tmt062 == "01")
        {
            gcl = $"关闭";
        }
        else if (tmt062 == "10")
        {
            gcl = $"打开";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT062",
            DQBBS = "0xC0",
            //TMT062 自锁阀1
            DQYSZ = dataString10.Substring(6, 2),
            DQYSZ16 =  tmt062_16 ,
            DQGCZ = gcl
        });
        var dataString11 = Body.Skip(47).Take(1).ToBinString(8);
        var tmt063 = dataString11.Substring(0, 2);
        var tmt063_16 = $"{Convert.ToInt16(dataString11.Substring(0, 2), 2).ToString("X2")}";
        if (tmt063 == "01")
        {
            gcl = $"关闭";
        }
        else if (tmt063 == "10")
        {
            gcl = $"打开";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT063",
            DQBBS = "0xC0",
            //TMT063 自锁阀2
            DQYSZ = dataString11.Substring(0, 2),
            DQYSZ16 =  tmt063_16 ,
            DQGCZ = gcl
        });
        var tmt064 = dataString11.Substring(2, 1);
        var tmt064_16 = $"{Convert.ToInt16(dataString11.Substring(2, 1), 2).ToString("X")}";
        if (tmt064 == "0")
        {
            gcl = $"否";
        }
        else if (tmt064 == "1")
        {
            gcl = $"是";
        }
        else
        {
            gcl = $"异常";
        }
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT064",
            DQBBS = "0xC0",
            //TMT064 指令/时间到退出
            DQYSZ = dataString11.Substring(2, 1),
            DQYSZ16 =  tmt064_16 ,
            DQGCZ = gcl
        });
        items.Add(new Cxapidqlog1v1Entity()
        {
            ID = "",
            DQSIDN = "TMT065",
            DQBBS = "0xC0",
            //TMT065 保留2
            DQYSZ = dataString11.Substring(3, 5),
            DQYSZ16 = $"{Convert.ToInt16(dataString11.Substring(3, 5), 2).ToString("X2")}",
            DQGCZ = "保留2"
        });

        return items;
    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Cxapidqlog1Entity ParseLog()
    {
        var ret = new Cxapidqlog1Entity();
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
        //遥测请求指令计数
        ret.TMT001 = Body.Take(1).ToBinString(8);
        //RS422总线正确接收指令计数
        ret.TMT002 = Body.Skip(1).Take(1).ToBinString(8);
        // RS422总线错误帧计数
        ret.TMT003 = Body.Skip(2).Take(1).ToBinString(8);
        //TMT004 最近执行指令码
        ret.TMT004 = Body.Skip(3).Take(2).ToBinString();
        // TMT005 贮供高压传感器（HP）遥测
        ret.TMT005 = Body.Skip(5).Take(2).ToBinString();
        //TMT006 贮供低压传感器2（LP2）遥测
        ret.TMT006 = Body.Skip(7).Take(2).ToBinString();
        var dataString2 = Body.Skip(9).Take(1).ToBinString(8);
        // TMT007 电磁阀SV1状态遥测
        ret.TMT007 = dataString2.Substring(0, 2);
        // TMT008 电磁阀SV2状态遥测
        ret.TMT008 = dataString2.Substring(2, 2);
        // TMT009 电磁阀SV1状态遥测
        ret.TMT009 = dataString2.Substring(4, 2);
        // TMT010 电磁阀SV2状态遥测
        ret.TMT010 = dataString2.Substring(6, 2);
        var dataString3 = Body.Skip(10).Take(1).ToBinString(8);
        // TMT011 电磁阀SV5状态遥测
        ret.TMT011 = dataString3.Substring(0, 2);
        // TMT012 截止阀1状态遥测
        ret.TMT012 = dataString3.Substring(2, 2);
        // TMT013 截止阀2状态遥测
        ret.TMT013 = dataString3.Substring(4, 2);
        // TMT014 PPU待机准备标志位
        ret.TMT014 = dataString3.Substring(6, 2);
        // TMT015 当前点火有效次数
        ret.TMT015 = Body.Skip(11).Take(1).ToBinString(8);
        var dataString4 = Body.Skip(12).Take(1).ToBinString(8);
        // TMT016 PPU母线欠压保护状态
        ret.TMT016 = dataString4.Substring(0, 1);
        // TMT017 PPU母线过流保护状态
        ret.TMT017 = dataString4.Substring(1, 1);
        // TMT018 阳极输出电流异常标志位
        ret.TMT018 = dataString4.Substring(2, 1);
        // TMT019 阳极输出电流超限标志位
        ret.TMT019 = dataString4.Substring(3, 1);
        // TMT020 低压区压力过高状态遥测
        ret.TMT020 = dataString4.Substring(4, 2);
        // TMT021 低压区压力过低状态遥测
        ret.TMT021 = dataString4.Substring(6, 2);
        var dataString5 = Body.Skip(13).Take(1).ToBinString(8);
        // TMT022 PPU阳极电源开关机状态量
        ret.TMT022 = dataString5.Substring(0, 2);
        // TMT023 PPU阴极加热电源开关机状态量
        ret.TMT023 = dataString5.Substring(2, 2);
        // TMT024 PPU阴极点火电源开关机状态量
        ret.TMT024 = dataString5.Substring(4, 2);
        // TMT025 触持电源开机状态
        ret.TMT025 = dataString5.Substring(6, 2);
        var dataString6 = Body.Skip(14).Take(1).ToBinString(8);
        // TMT026 励磁电源开机状态
        ret.TMT026 = dataString6.Substring(0, 2);
        // TMT027 比例阀调压控制异常退出
        ret.TMT027 = dataString6.Substring(2, 2);
        // TMT028 阴极点火时间超时异常退出
        ret.TMT028 = dataString6.Substring(4, 2);
        // TMT029 阴极加热电流异常退出
        ret.TMT029 = dataString6.Substring(6, 2);
        var dataString7 = Body.Skip(15).Take(1).ToBinString(8);
        // TMT030 阴极点火电压异常退出
        ret.TMT030 = dataString7.Substring(0, 2);
        // TMT031 阳极点火时间超时异常退出
        ret.TMT031 = dataString7.Substring(2, 2);
        // TMT032 阳极电压异常退出
        ret.TMT032 = dataString7.Substring(4, 2);
        // TMT033 阳极过流保护退出
        ret.TMT033 = dataString7.Substring(6, 2);
        var dataString8 = Body.Skip(16).Take(1).ToBinString(8);
        // TMT034 阳极电流限流长时间维持退出
        ret.TMT034 = dataString8.Substring(0, 2);
        // TMT035 励磁电流异常退出
        ret.TMT035 = dataString8.Substring(2, 2);
        // TMT036 PPCU电源断电退出
        ret.TMT036 = dataString8.Substring(4, 2);
        // TMT037 预留1
        ret.TMT037 = dataString8.Substring(6, 2);
        // TMT038 电推进工作模式字
        ret.TMT038 = Body.Skip(17).Take(1).ToBinString(8);
        // TMT039 工作子模式
        ret.TMT039 = Body.Skip(18).Take(1).ToBinString(8);
        // TMT040 阴极加热输出电流
        ret.TMT040 = Body.Skip(19).Take(2).ToBinString();
        // TMT041 阴极加热输出电压
        ret.TMT041 = Body.Skip(21).Take(2).ToBinString();
        // TMT042 阴极触持电流
        ret.TMT042 = Body.Skip(23).Take(2).ToBinString();
        // TMT043 阴极触持电压
        ret.TMT043 = Body.Skip(25).Take(2).ToBinString();
        // TMT044 阳极电源输出电流
        ret.TMT044 = Body.Skip(27).Take(2).ToBinString();
        // TMT045 阳极电源输出电压
        ret.TMT045 = Body.Skip(29).Take(2).ToBinString();
        // TMT046 阳极励磁电流
        ret.TMT046 = Body.Skip(31).Take(2).ToBinString();
        // TMT047 阳极励磁电压
        ret.TMT047 = Body.Skip(33).Take(2).ToBinString();
        // TMT048 本次阳极点火时长
        ret.TMT048 = Body.Skip(35).Take(2).ToBinString();
        // TMT049 比例阀回采控制电流
        ret.TMT049 = Body.Skip(37).Take(2).ToBinString();
        // TMT050 比例阀/稳压器控制误差
        ret.TMT050 = Body.Skip(39).Take(2).ToBinString();
        // TMT051 推力器点火累计时长
        ret.TMT051 = Body.Skip(41).Take(4).ToBinString(32);
        var dataString9 = Body.Skip(45).Take(1).ToBinString(8);
        // TMT052 流量控制模式
        ret.TMT052 = dataString9.Substring(0, 2);
        // TMT053 控制策略类型
        ret.TMT053 = dataString9.Substring(2, 2);
        // TMT054 自锁阀序号
        ret.TMT054 = dataString9.Substring(4, 2);
        // TMT055 阴极加热电源电流有效性标志
        ret.TMT055 = dataString9.Substring(6, 1);
        // TMT056 阳极电源有效性标志
        ret.TMT056 = dataString9.Substring(7, 1);
        var dataString10 = Body.Skip(46).Take(1).ToBinString(8);
        // TMT057 比例阀加电状态遥测
        ret.TMT057 = dataString10.Substring(0, 2);
        // TMT058 比例阀加电状态遥测
        ret.TMT058 = dataString10.Substring(2, 1);
        // TMT059 点火电源电压有效性标志
        ret.TMT059 = dataString10.Substring(3, 1);
        // TMT060 励磁电源电流有效性标志
        ret.TMT060 = dataString10.Substring(4, 1);
        // TMT061 电源可用性标志
        ret.TMT061 = dataString10.Substring(5, 1);
        // TMT062 自锁阀1
        ret.TMT062 = dataString10.Substring(6, 2);
        var dataString11 = Body.Skip(47).Take(1).ToBinString(8);
        // TMT063 自锁阀2
        ret.TMT063 = dataString11.Substring(0, 2);
        // TMT064 指令/时间到退出
        ret.TMT064 = dataString11.Substring(2, 1);
        // TMT065 保留2
        ret.TMT065 = dataString11.Substring(3, 5);
        //获取时间作为单据单号
        var sj = $"{DateTime.Now:yyyyMMddHHmmss}";
        ret.ZLDH = sj;
        return ret;
    }
}
