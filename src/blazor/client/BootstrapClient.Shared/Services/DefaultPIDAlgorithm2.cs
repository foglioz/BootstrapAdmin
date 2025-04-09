
//百度

//using System.Security.Cryptography;

//namespace BootstrapClient.Web.Shared.Services;

//class DefaultPIDAlgorithm2 : IPIDAlgorithmService
//{
//    private PIDData _pidState = new PIDData();
//    private float _lastOutput = 0; // 用于输出变化率限制的缓存值
//    private const float MaxOutput = 50.0f;  // 最大输出电流
//    private const float MinOutput = 4.0f;   // 最小输出电流
//    private const float MaxChangePerCycle = 0.5f; // 每周期最大变化量

//    public double Calculate(float setKpa, float measuredKpa, float kp, float tiMs, float tdMs, int deltaTimeMs)
//    {
//        // 时间单位转换（毫秒→秒）
//        float deltaTimeSec = deltaTimeMs / 1000f;

//        // 更新PID状态
//        _pidState.SetValue = setKpa;
//        _pidState.ActualValue = measuredKpa;
//        _pidState.Err = setKpa - measuredKpa;

//        // 计算积分项（抗除零保护）
//        if (tiMs > 0)
//        {
//            _pidState.Integral += _pidState.Err * deltaTimeSec;
//        }

//        // 计算微分项
//        if (deltaTimeSec > 0)
//        {
//            _pidState.Derivative = (_pidState.Err - _pidState.Err_Last) / deltaTimeSec;
//        }

//        // 计算PID系数
//        float tiSec = tiMs / 1000f;
//        float tdSec = tdMs / 1000f;
//        float Ki = tiSec > 0 ? kp / tiSec : 0;
//        float Kd = kp * tdSec;

//        // 计算PID输出
//        float output = kp * _pidState.Err
//                     + Ki * _pidState.Integral
//                     + Kd * _pidState.Derivative;

//        // 输出变化率限制
//        output = Math.Clamp(output,
//            _lastOutput - MaxChangePerCycle,
//            _lastOutput + MaxChangePerCycle);

//        // 输出值限幅
//        output = Math.Clamp(output, MinOutput, MaxOutput);

//        // 更新状态记录
//        _pidState.Err_Last = _pidState.Err;
//        _lastOutput = output;

//        // 返回结果并保留两位小数
//        return Math.Round(output, 4);
//    }
//}

//class PIDData
//{
//    public float SetValue { get; set; }
//    public float ActualValue { get; set; }
//    public float Err { get; set; }
//    public float Err_Last { get; set; } = 0;
//    public float Kp { get; set; }
//    public float Ki { get; set; }
//    public float Kd { get; set; }
//    public float Integral { get; set; } = 0;
//    public float Derivative { get; set; } = 0;
//    public float DeltaTime { get; set; }
//}




////deep



//namespace BootstrapClient.Web.Shared.Services;

//class DefaultPIDAlgorithm2 : IPIDAlgorithmService
//{
//    private PIDData _pidState = new PIDData();
//    private float _lastOutput = 4f; // 初始输出4mA

//    public double Calculate(float setKpa, float measuredKpa, float kp, float tiMs, float tdMs, int deltaTimeMs)
//    {
//        float deltaTimeSec = deltaTimeMs / 1000f;

//        // 计算误差
//        float err = setKpa - measuredKpa;

//        // 计算积分项
//        _pidState.Integral += err * deltaTimeSec;

//        // 计算微分项
//        float derivative = (deltaTimeSec != 0) ?
//            ((err - _pidState.Err_Last) / deltaTimeSec) : 0f;

//        // 计算Ki/Kd系数
//        float Ki = (tiMs != 0) ?
//            (kp * deltaTimeSec * 1000f / tiMs) : 0f;
//        float Kd = (deltaTimeSec != 0) ?
//            (kp * (tdMs / 1000f) / deltaTimeSec) : 0f;

//        // PID计算
//        float output = kp * err +
//                      Ki * _pidState.Integral +
//                      Kd * derivative;

//        // 输出限幅
//        output = Math.Clamp(output, 4f, 50f);

//        // 输出变化率限制
//        float delta = output - _lastOutput;
//        if (delta > 1f) output = _lastOutput + 1f;
//        else if (delta < -1f) output = _lastOutput - 1f;

//        output = Math.Clamp(output, 4f, 50f); // 二次限幅

//        // 更新状态
//        _lastOutput = output;
//        _pidState.Err_Last = err;

//        return Math.Round(output, 4); // 保留两位小数
//    }
//}

//class PIDData
//{
//    public float SetValue { get; set; }
//    public float ActualValue { get; set; }
//    public float Err { get; set; }
//    public float Err_Last { get; set; } = 0;
//    public float Kp { get; set; }
//    public float Ki { get; set; }
//    public float Kd { get; set; }
//    public float Integral { get; set; } = 0;
//    public float Derivative { get; set; } = 0;
//    public float DeltaTime { get; set; }
//}



//bai 2


//using System.Security.Cryptography;

//namespace BootstrapClient.Web.Shared.Services;

//class DefaultPIDAlgorithm2 : IPIDAlgorithmService
//{
//    private PIDData _pidState = new PIDData();
//    private float _lastOutput = 0; // 用于输出变化率限制的缓存值
//    private const float MaxChangePerCycle = 0.5f; // 每周期最大变化幅度(单位mA)

//    public double Calculate(float setKpa, float measuredKpa, float kp, float tiMs, float tdMs, int deltaTimeMs)
//    {
//        // 时间单位转换（毫秒→秒）
//        float deltaTimeSec = deltaTimeMs / 1000f;

//        // 更新PID状态
//        _pidState.SetValue = setKpa;
//        _pidState.ActualValue = measuredKpa;
//        _pidState.Err = setKpa - measuredKpa;

//        // 计算PID参数
//        float ki = (tiMs != 0) ? kp * deltaTimeSec / (tiMs / 1000f) : 0;
//        float kd = kp * (tdMs / 1000f) / deltaTimeSec;

//        // 比例项
//        float proportional = kp * _pidState.Err;

//        // 积分项（带积分限幅）
//        _pidState.Integral += ki * _pidState.Err;
//        _pidState.Integral = Math.Clamp(_pidState.Integral, -10f, 10f); // 积分限幅±10

//        // 微分项
//        float derivative = kd * (_pidState.Err - _pidState.Err_Last);

//        // PID输出计算
//        float output = proportional + _pidState.Integral + derivative;

//        // 输出变化率限制
//        float change = output - _lastOutput;
//        if (Math.Abs(change) > MaxChangePerCycle)
//        {
//            output = _lastOutput + Math.Sign(change) * MaxChangePerCycle;
//        }

//        // 更新历史状态
//        _pidState.Err_Last = _pidState.Err;
//        _lastOutput = output;

//        // 返回毫安值，保留2位小数（假设输出范围0-20mA）
//        return Math.Round(Math.Clamp(output, 0f, 20f), 2);
//    }
//}

//class PIDData
//{
//    public float SetValue { get; set; }
//    public float ActualValue { get; set; }
//    public float Err { get; set; }
//    public float Err_Last { get; set; } = 0;
//    public float Kp { get; set; }
//    public float Ki { get; set; }
//    public float Kd { get; set; }
//    public float Integral { get; set; } = 0;
//    public float Derivative { get; set; } = 0;
//    public float DeltaTime { get; set; }
//}




//ds2

namespace BootstrapClient.Web.Shared.Services;

class DefaultPIDAlgorithm2 : IPIDAlgorithmService
{
    private PIDData _pidState = new PIDData();
    private float _lastOutput = 40f; // 修正初始值为40f（对应40mA）
    private float _Xl = 45f; // 默认限流45f（对应45mA）

    public double Calculate(float setKpa, float measuredKpa, float kp, float tiMs, float tdMs, int deltaTimeMs)
    {
        float deltaTimeSec = deltaTimeMs / 1000f;
        float err = setKpa - measuredKpa;

        // 计算误差百分比（处理setKpa=0的情况）
        float errorPercentage = setKpa != 0 ?
            Math.Abs(err) / setKpa * 100 :
            float.PositiveInfinity;

        // 计算积分项
        _pidState.Integral += err * deltaTimeSec;

        // 计算微分项
        float derivative = deltaTimeSec != 0 ?
            (err - _pidState.Err_Last) / deltaTimeSec : 0f;

        // 计算PID系数（修正Ki计算，移除多余的deltaTimeSec）
        float Ki = (tiMs != 0) ?
            (kp * 1000f / tiMs) : 0f; // 修正Ki计算公式
        float Kd = (tdMs != 0) ?
            (kp * (tdMs / 1000f) / deltaTimeSec) : 0f;

        // PID计算
        float output = kp * err +
                      Ki * _pidState.Integral +
                      Kd * derivative;

        if (setKpa <= 44)
        { _Xl = 50f; }
        else if (setKpa == 46)
        { _Xl = 55f; }
        else if (setKpa == 48)
        { _Xl = 60f; }
        else if (setKpa == 50)
        { _Xl = 65f; }
        else if (setKpa > 50)
        { _Xl = 75f; }
        // 输出限幅
        output = Math.Clamp(output, 4f, _Xl);

        // 动态变化率限制
        if (errorPercentage <= 3f) // 误差≤3%时限制变化率
        {
            float delta = output - _lastOutput;
            if (delta > 1f) output = _lastOutput + 0.1f;
            else if (delta < -1f) output = _lastOutput - 0.1f;
            output = Math.Clamp(output, 4f, _Xl);
        }
        else

        {
            float delta = output - _lastOutput;
            if (delta > 1f) output = _lastOutput + 2f;
            else if (delta < -1f) output = _lastOutput - 2.1f;
            output = Math.Clamp(output, 4f, _Xl);
        }

        // 更新状态
        _lastOutput = output;
        _pidState.Err_Last = err;

        return Math.Round(output, 4);
    }
}

class PIDData
{
    public float SetValue { get; set; }
    public float ActualValue { get; set; }
    public float Err { get; set; }
    public float Err_Last { get; set; } = 0;
    public float Kp { get; set; }
    public float Ki { get; set; }
    public float Kd { get; set; }
    public float Integral { get; set; } = 0;
    public float Derivative { get; set; } = 0;
    public float DeltaTime { get; set; }
}


















//class DefaultPIDAlgorithm2 : IPIDAlgorithmService
//{
//    public double Calculate(float setVoltage, float actualCurrent, float kp, float tiMs, float tdMs, int deltaTimeMs)
//    {
//        // 时间单位转换（毫秒→秒）
//        float deltaTimeSec = deltaTimeMs / 1000f;
//        float tiSec = tiMs / 1000f;
//        float tdSec = tdMs / 1000f;

//        // 系数计算
//        float ki = (tiSec > 0) ? kp * deltaTimeSec / tiSec : 0;
//        float kd = (tdSec > 0) ? kp * tdSec / deltaTimeSec : 0;

//        var pid = new PIDData
//        {
//            SetValue = setVoltage,
//            ActualValue = actualCurrent,
//            Kp = kp * 0.8f,          // 降低比例系数（原值×0.6）
//            Ki = ki * 0.4f,          // 降低积分系数（原值×0.4）
//            Kd = kd * 2.0f,          // 增强微分系数（原值×2.0）
//            DeltaTime = deltaTimeSec
//        };

//        // 误差计算
//        pid.Err = pid.SetValue - pid.ActualValue;

//        // 抗积分饱和逻辑
//        if (Math.Abs(pid.Err) < 50)   // 缩小死区范围（200→50）
//        {
//            pid.Integral += pid.Err * deltaTimeSec;
//            pid.Integral = Math.Clamp(pid.Integral, -300, 300); // 收紧积分限幅（±1000→±300）
//        }

//        // 微分项计算（带滤波）
//        float derivative = (pid.Err - pid.Err_Last) / deltaTimeSec;
//        pid.Derivative = 0.3f * pid.Derivative + 0.7f * derivative; // 加强滤波效果（0.6→0.3）

//        // PID输出（电压信号）
//        pid.Voltage = pid.Kp * pid.Err
//                    + pid.Ki * pid.Integral
//                    + pid.Kd * pid.Derivative;

//        // 电压转电流（示例：1V=50mA）


//        const float voltageToCurrentRatio = 50;
//        pid.OutputCurrent = pid.Voltage * voltageToCurrentRatio;

//        // 输出限幅（4-50mA标准）
//        pid.OutputCurrent = Math.Clamp(pid.OutputCurrent, 4, 50);

//        // 更新状态
//        pid.Err_Last = pid.Err;

//        return pid.OutputCurrent;
//    }
//}

//class PIDData
//{
//    public float SetValue { get; set; }
//    public float ActualValue { get; set; }
//    public float Err { get; set; }
//    public float Err_Last { get; set; }
//    public float Kp { get; set; }
//    public float Ki { get; set; }
//    public float Kd { get; set; }
//    public float Integral { get; set; }
//    public float Derivative { get; set; }
//    public float Voltage { get; set; }
//    public float OutputCurrent { get; set; }
//    public float DeltaTime { get; set; }
//}






























///20250324 上午

//class DefaultPIDAlgorithm2 : IPIDAlgorithmService
//{
//    private DateTime _lastUpdateTime = DateTime.Now;
//    private float _currentResistance = 300f;  // 初始电阻值

//    public double Calculate(float setVoltage, float actualCurrent, float kp, float tiMs, float tdMs, int deltaTimeMs)
//    {
//        // 1. 动态更新电阻值（模拟温度影响）
//        UpdateResistance();

//        // 2. 时间单位转换
//        float deltaTimeSec = deltaTimeMs / 1000f;
//        float tiSec = tiMs / 1000f;
//        float tdSec = tdMs / 1000f;

//        // 3. 自适应PID系数计算
//        var pid = new PIDData
//        {
//            SetValue = setVoltage,
//            ActualValue = actualCurrent,
//            Kp = kp * (290f / _currentResistance), // 电阻补偿系数
//            Ki = (tiSec > 0) ? (kp * 0.8f) * deltaTimeSec / tiSec : 0,
//            Kd = (tdSec > 0) ? (kp * 1.2f) * tdSec / deltaTimeSec : 0,
//            DeltaTime = deltaTimeSec,
//            Resistance = _currentResistance
//        };
//        //var pid = new PIDData
//        //        {
//        //            SetValue = setVoltage,
//        //            ActualValue = actualCurrent,
//        //            Kp = kp * 0.8f,          // 降低比例系数（原值×0.6）
//        //            Ki = ki * 0.4f,          // 降低积分系数（原值×0.4）
//        //            Kd = kd * 2.0f,          // 增强微分系数（原值×2.0）
//        //            DeltaTime = deltaTimeSec
//        //        };

//        // 4. 误差计算（带死区滤波）
//        pid.Err = ApplyDeadband(pid.SetValue - pid.ActualValue, 0.5f);

//        // 5. 智能积分控制
//        UpdateIntegral(ref pid);

//        // 6. 改进型微分计算
//        pid.Derivative = 0.7f * pid.Derivative +
//                        0.3f * (pid.Err - pid.Err_Last) / deltaTimeSec;

//        // 7. 动态电压补偿
//        float baseVoltage = pid.ActualValue * _currentResistance / 1000f;
//        pid.Voltage = baseVoltage + pid.Kp * pid.Err +
//                     pid.Ki * pid.Integral +
//                     pid.Kd * pid.Derivative;

//        // 8. 多级输出控制
//        pid.OutputCurrent = DynamicCurrentControl(pid);

//        // 状态更新
//        pid.Err_Last = pid.Err;
//        _lastUpdateTime = DateTime.Now;

//        return pid.OutputCurrent;
//    }

//    // 动态电阻更新（每分钟+16.67Ω）
//    private void UpdateResistance()
//    {
//        var timeSpan = DateTime.Now - _lastUpdateTime;
//        if (timeSpan.TotalMinutes >= 1 && _currentResistance < 380)
//        {
//            _currentResistance = Math.Min(380, _currentResistance + 8f);
//        }
//    }

//    // 智能积分管理
//    private void UpdateIntegral(ref PIDData pid)
//    {
//        if (Math.Abs(pid.Err) < 5) // 进入稳定区
//        {
//            pid.Integral *= 0.95f;  // 主动衰减积分
//            if (Math.Abs(pid.Integral) > 50)
//            {
//                pid.Integral *= 0.8f; // 强衰减模式
//            }
//        }
//        else
//        {
//            pid.Integral += pid.Err * pid.DeltaTime;
//        }

//        pid.Integral = Math.Clamp(pid.Integral, -100, 100);
//    }

//    // 动态电流输出策略
//    private float DynamicCurrentControl(PIDData pid)
//    {
//        const float maxCurrent = 55f;
//        const float minCurrent = 4f;

//        // 动态增益调整
//        float errorRatio = Math.Abs(pid.Err) / pid.SetValue;
//        float adaptiveGain = errorRatio > 0.1 ? 1.2f : 0.8f;

//        float current = pid.Voltage * 1000f / pid.Resistance; // 欧姆定律

//        // 噪声抑制
//        if (Math.Abs(current - pid.OutputCurrent) < 0.5)
//        {
//            current = pid.OutputCurrent; // 维持稳定
//        }

//        return Math.Clamp(current * adaptiveGain, minCurrent, maxCurrent);
//    }

//    // 死区处理
//    private float ApplyDeadband(float value, float threshold)
//    {
//        return Math.Abs(value) < threshold ? 0 : value;
//    }
//}

//class PIDData
//{
//    public float SetValue { get; set; }     // 目标电压值（V）
//    public float ActualValue { get; set; }  // 反馈电流值（mA）
//    public float Err { get; set; }
//    public float Err_Last { get; set; }
//    public float Kp { get; set; }
//    public float Ki { get; set; }
//    public float Kd { get; set; }
//    public float Integral { get; set; }
//    public float Derivative { get; set; }
//    public float Voltage { get; set; }
//    public float OutputCurrent { get; set; }
//    public float DeltaTime { get; set; }
//    public float Resistance { get; set; }   // 当前电阻值
//}
