
using System.Security.Cryptography;

namespace BootstrapClient.Web.Shared.Services;

class DefaultPIDAlgorithm2 : IPIDAlgorithmService
{
    public double Calculate(float setVoltage, float actualCurrent, float kp, float tiMs, float tdMs, int deltaTimeMs)
    {
        // 时间单位转换（毫秒→秒）
        float deltaTimeSec = deltaTimeMs / 1000f;
        float tiSec = tiMs / 1000f;
        float tdSec = tdMs / 1000f;

        // 系数计算
        float ki = (tiSec > 0) ? kp * deltaTimeSec / tiSec : 0;
        float kd = (tdSec > 0) ? kp * tdSec / deltaTimeSec : 0;

        var pid = new PIDData
        {
            SetValue = setVoltage,
            ActualValue = actualCurrent,
            Kp = kp * 0.8f,          // 降低比例系数（原值×0.6）
            Ki = ki * 0.4f,          // 降低积分系数（原值×0.4）
            Kd = kd * 2.0f,          // 增强微分系数（原值×2.0）
            DeltaTime = deltaTimeSec
        };

        // 误差计算
        pid.Err = pid.SetValue - pid.ActualValue;

        // 抗积分饱和逻辑
        if (Math.Abs(pid.Err) < 50)   // 缩小死区范围（200→50）
        {
            pid.Integral += pid.Err * deltaTimeSec;
            pid.Integral = Math.Clamp(pid.Integral, -300, 300); // 收紧积分限幅（±1000→±300）
        }

        // 微分项计算（带滤波）
        float derivative = (pid.Err - pid.Err_Last) / deltaTimeSec;
        pid.Derivative = 0.3f * pid.Derivative + 0.7f * derivative; // 加强滤波效果（0.6→0.3）

        // PID输出（电压信号）
        pid.Voltage = pid.Kp * pid.Err
                    + pid.Ki * pid.Integral
                    + pid.Kd * pid.Derivative;

        // 电压转电流（示例：1V=50mA）
        const float voltageToCurrentRatio = 50;
        pid.OutputCurrent = pid.Voltage * voltageToCurrentRatio;

        // 输出限幅（4-50mA标准）
        pid.OutputCurrent = Math.Clamp(pid.OutputCurrent, 4, 50);

        // 更新状态
        pid.Err_Last = pid.Err;

        return pid.OutputCurrent;
    }
}

class PIDData
{
    public float SetValue { get; set; }
    public float ActualValue { get; set; }
    public float Err { get; set; }
    public float Err_Last { get; set; }
    public float Kp { get; set; }
    public float Ki { get; set; }
    public float Kd { get; set; }
    public float Integral { get; set; }
    public float Derivative { get; set; }
    public float Voltage { get; set; }
    public float OutputCurrent { get; set; }
    public float DeltaTime { get; set; }
}
