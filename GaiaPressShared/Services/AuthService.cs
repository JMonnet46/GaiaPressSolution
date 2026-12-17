using Microsoft.JSInterop;

namespace GaiaPressShared.Services;

public class AuthService
{
    private readonly IJSRuntime _jsRuntime;
    private const string StorageKeyUser = "gaiaPressAuthUser";
    private const string StorageKeyEntreprise = "gaiaPressAuthRefEntreprise";

    public string? CurrentUserName { get; private set; }
    public string? CurrentRefEntreprise { get; private set; } // <-- Ajout de RefEntreprise
    public bool IsAuthenticated { get; private set; }
    public event Action? OnAuthStateChanged;

    public AuthService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    // Initialise l'authentification au démarrage de l'application
    public async Task InitializeAsync()
    {
        try
        {
            var storedUser = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", StorageKeyUser);
            var storedEntreprise = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", StorageKeyEntreprise);

            if (!string.IsNullOrEmpty(storedUser))
            {
                CurrentUserName = storedUser;
                CurrentRefEntreprise = storedEntreprise; // <-- Charge RefEntreprise
                IsAuthenticated = true;
                OnAuthStateChanged?.Invoke();
            }
        }
        catch
        {
            // JS non disponible pendant le prerendering
        }
    }

    // Met à jour le mot de passe (simulé pour l'instant)
    public async Task<bool> ChangePasswordAsync(string userName, string newPassword)
    {
        await Task.Delay(100);
        return true;
    }

    // Connexion avec RefEntreprise
    public async Task LoginAsync(string userName, string refEntreprise, bool rememberMe = false)
    {
        CurrentUserName = userName;
        CurrentRefEntreprise = refEntreprise; // <-- Stocke RefEntreprise
        IsAuthenticated = true;

        // Stocke dans localStorage si "Se souvenir de moi"
        if (rememberMe)
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", StorageKeyUser, userName);
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", StorageKeyEntreprise, refEntreprise);
        }

        OnAuthStateChanged?.Invoke();
    }

    // Déconnexion
    public async Task LogoutAsync()
    {
        IsAuthenticated = false;
        CurrentUserName = null;
        CurrentRefEntreprise = null;

        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", StorageKeyUser);
        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", StorageKeyEntreprise);

        OnAuthStateChanged?.Invoke();
    }
}