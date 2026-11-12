$ErrorActionPreference = 'Stop'

$secure = Read-Host 'Nhap mat khau admin (toi thieu 10 ky tu)' -AsSecureString
$ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure)
try {
    $password = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr)
    if ([string]::IsNullOrWhiteSpace($password) -or $password.Length -lt 10) {
        throw 'Mat khau phai co it nhat 10 ky tu.'
    }

    $salt = New-Object byte[] 16
    $rng = [Security.Cryptography.RandomNumberGenerator]::Create()
    try { $rng.GetBytes($salt) } finally { $rng.Dispose() }

    $pbkdf2 = New-Object Security.Cryptography.Rfc2898DeriveBytes($password, $salt, 150000)
    try { $derived = $pbkdf2.GetBytes(32) } finally { $pbkdf2.Dispose() }

    $saltText = [Convert]::ToBase64String($salt)
    $hashText = [Convert]::ToBase64String($derived)
    Write-Output ("PBKDF2`$150000`${0}`${1}" -f $saltText, $hashText)
}
finally {
    $password = $null
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr)
}
