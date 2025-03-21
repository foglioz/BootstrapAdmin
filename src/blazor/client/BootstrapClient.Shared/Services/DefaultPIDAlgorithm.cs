//// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
//// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
//// Website: https://admin.blazor.zone

//using System.Security.Cryptography;

//namespace BootstrapClient.Web.Shared.Services;

//class DefaultPIDAlgorithm : IPIDAlgorithmService
//{
//    public double Calculate(float setSpeed, float actualSpeed, float kp, float ki, float kd, int StaTime)
//    {
//        var pid = new PIDData
//        {
//            SetSpeed = setSpeed,//目标电压值
//            ActualSpeed = actualSpeed,//低压压传1的实际电压值
//            Kp = kp,
//            Ki = ki,
//            Kd = kd,
//        };
//        pid.Err = pid.SetSpeed - pid.ActualSpeed;//计算差距值
//        int index;
//        if (pid.ActualSpeed > pid.Umax)
//        {
//            if (Math.Abs(pid.Err) > 200)
//            {
//                index = 0;
//            }
//            else
//            {
//                index = 1;
//                if (pid.Err < 0)
//                {
//                    pid.Integral += pid.Err;
//                }
//            }
//        }
//        else if (pid.ActualSpeed < pid.Umin)
//        {
//            if (Math.Abs(pid.Err) > 200)
//            {
//                index = 0;
//            }
//            else
//            {
//                index = 1;
//                if (pid.Err > 0)
//                {
//                    pid.Integral += pid.Err;
//                }
//            }
//        }
//        else
//        {
//            if (Math.Abs(pid.Err) > 200)
//            {
//                index = 0;
//            }
//            else
//            {
//                index = 1;
//                pid.Integral += pid.Err;
//            }
//        }
//        pid.Voltage = pid.Kp * pid.Err + index * pid.Ki * pid.Integral + pid.Kd * (pid.Err - pid.Err_Last);
//        pid.Err_Last = pid.Err;
//        pid.ActualSpeed = pid.Voltage * 1.0;
//        return pid.ActualSpeed;
//    }
//    //public string Xx(string SelectedPIDOption)
//    //{

//    //    return SelectedPIDOption;
//    //}
//}

//class PIDData()
//{
//    public float SetSpeed { get; set; }

//    public double ActualSpeed { get; set; }

//    public double Err { get; set; }

//    public double Err_Last { get; set; }

//    public float Kp { get; set; }

//    public float Ki { get; set; }

//    public float Kd { get; set; }

//    public double Voltage { get; set; }

//    public double Integral { get; set; }

//    public float Umax { get; set; } = 80;

//    //public float Umin { get; set; } = -200;
//    public float Umin { get; set; } = -200;
//}
