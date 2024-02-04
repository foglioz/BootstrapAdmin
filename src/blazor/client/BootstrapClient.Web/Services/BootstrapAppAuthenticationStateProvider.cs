// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using Bootstrap.Security.Blazor;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace BootstrapClient.Web.Services;

/// <summary>
/// 
/// </summary>
class BootstrapAppAuthenticationStateProvider : AuthenticationStateProvider, IHostEnvironmentAuthenticationStateProvider
{
    private Task<AuthenticationState>? _authenticationStateTask;

    private IBootstrapAdminService RoleService { get; }

    private string SimulateUserName { get; }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="roleService"></param>
    /// <param name="configuration"></param>
    public BootstrapAppAuthenticationStateProvider(IBootstrapAdminService roleService, IConfiguration configuration)
    {
        RoleService = roleService;
        SimulateUserName = configuration.GetValue<string>(nameof(SimulateUserName));
    }

    /// <summary>
    /// GetAuthenticationStateAsync 方法
    /// </summary>
    /// <returns></returns>
    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var state = await _authenticationStateTask!;
        var isAuth = state.User.Identity?.IsAuthenticated ?? false;

        // 未授权并且模拟账户逻辑
        if (!isAuth && !string.IsNullOrEmpty(SimulateUserName))
        {
            var claimsIdentity = new ClaimsIdentity(new Claim[]
            {
                new(ClaimTypes.Name, SimulateUserName)
            }, CookieAuthenticationDefaults.AuthenticationScheme);
            state = new AuthenticationState(new ClaimsPrincipal(claimsIdentity));
            _authenticationStateTask = Task.FromResult(state);
            isAuth = true;
        }

        // 设置角色
        if (isAuth)
        {
            var userName = state.User.Identity?.Name;
            if (!string.IsNullOrEmpty(userName))
            {
                var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
                RoleService.GetRoles(userName).ForEach(roleName => identity.AddClaim(new Claim(ClaimTypes.Role, roleName)));
                state.User.AddIdentity(identity);
            }
        }
        return state;
    }

    /// <summary>
    /// SetAuthenticationState 方法
    /// </summary>
    /// <param name="authenticationStateTask"></param>
    public void SetAuthenticationState(Task<AuthenticationState> authenticationStateTask)
    {
        _authenticationStateTask = authenticationStateTask ?? throw new ArgumentNullException(nameof(authenticationStateTask));
        NotifyAuthenticationStateChanged(_authenticationStateTask);
    }
}
