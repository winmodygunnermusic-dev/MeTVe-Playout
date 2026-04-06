using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using MeTVePlayout.Models;

namespace MeTVePlayout.Services
{
    public class AccountService
    {
        private readonly AppSnapshot _snapshot;

        public AccountService(AppSnapshot snapshot)
        {
            _snapshot = snapshot;
            _snapshot.EnsureInitialized();
        }

        public IList<OperatorAccount> GetAccounts()
        {
            return _snapshot.Accounts
                .OrderByDescending(a => a.Enabled)
                .ThenByDescending(a => a.IsBuiltIn)
                .ThenBy(a => a.DisplayName)
                .ToList();
        }

        public bool EnsureBuiltInAccounts()
        {
            bool changed = false;
            changed |= EnsureBuiltInAccount("metvepro", "MeTVe Pro Admin", "admin@metve.local", "metvepro", "MeTVe Pro Full", "Administrator, Scheduler, Graphics, Sales", "Primary full-version demo account.");
            changed |= EnsureBuiltInAccount("windowsdemo", "Windows Studio Demo", "windows@metve.local", "windowsdemo", "MeTVe Pro Full", "Operator, Producer, Moderator", "Demo account for Windows-linked onboarding.");
            changed |= EnsureBuiltInAccount("guestdemo", "MeTVe Guest Demo", "guest@metve.local", "guestdemo", "Demo", "Viewer, Scheduler", "Read-only style demo account for quick evaluation.");
            return changed;
        }

        public bool TrySignIn(string login, string password, out OperatorAccount account, out string message)
        {
            account = null;
            message = string.Empty;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                message = "Enter your username/email and password.";
                return false;
            }

            account = FindByLogin(login);
            if (account == null || !account.Enabled)
            {
                message = "Account not found.";
                return false;
            }

            if (!string.Equals(account.PasswordHash, ComputePasswordHash(password), StringComparison.OrdinalIgnoreCase))
            {
                account = null;
                message = "Incorrect password.";
                return false;
            }

            TouchLogin(account, "Signed in", account.DisplayName + " signed in using the MeTVe Pro account console.");
            message = "Signed in as " + account.DisplayName + ".";
            return true;
        }

        public bool TrySignInWindowsUser(string windowsUserName, out OperatorAccount account, out string message)
        {
            account = null;
            message = string.Empty;

            if (string.IsNullOrEmpty(windowsUserName))
            {
                message = "Windows user could not be detected.";
                return false;
            }

            account = _snapshot.Accounts.FirstOrDefault(a =>
                a.Enabled &&
                a.WindowsLinked &&
                string.Equals(a.WindowsUserName, windowsUserName, StringComparison.OrdinalIgnoreCase));

            if (account == null)
            {
                string generatedUserName = BuildAvailableUserName(windowsUserName);
                account = new OperatorAccount
                {
                    Id = Guid.NewGuid().ToString("N"),
                    UserName = generatedUserName,
                    DisplayName = windowsUserName + " Windows User",
                    Email = generatedUserName + "@metve.local",
                    PasswordHash = ComputePasswordHash("windows:" + windowsUserName),
                    Edition = "MeTVe Pro Full",
                    Roles = "Administrator, Operator, Producer",
                    Enabled = true,
                    IsBuiltIn = false,
                    WindowsLinked = true,
                    WindowsUserName = windowsUserName,
                    CreatedUtc = DateTime.UtcNow,
                    LastLoginUtc = DateTime.UtcNow,
                    Notes = "Auto-created Windows-linked MeTVe Pro full-version account."
                };
                _snapshot.Accounts.Add(account);
                AddAudit("accounts", "Created Windows account", account.DisplayName + " was created from Windows sign-in.");
            }
            else
            {
                TouchLogin(account, "Windows sign in", account.DisplayName + " signed in using Windows user mapping.");
            }

            message = "Signed in with Windows user " + windowsUserName + ".";
            return true;
        }

        public bool SignUp(string displayName, string userName, string email, string password, bool linkWindowsUser, string windowsUserName, bool proEdition, out OperatorAccount account, out string message)
        {
            account = null;
            message = string.Empty;

            displayName = (displayName ?? string.Empty).Trim();
            userName = SanitizeUserName((userName ?? string.Empty).Trim());
            email = (email ?? string.Empty).Trim();
            password = password ?? string.Empty;

            if (displayName.Length < 3 || userName.Length < 3 || password.Length < 4)
            {
                message = "Display name, username, and password are required.";
                return false;
            }

            if (_snapshot.Accounts.Any(a => string.Equals(a.UserName, userName, StringComparison.OrdinalIgnoreCase)))
            {
                message = "That username already exists.";
                return false;
            }

            if (!string.IsNullOrEmpty(email) && _snapshot.Accounts.Any(a => string.Equals(a.Email, email, StringComparison.OrdinalIgnoreCase)))
            {
                message = "That email address is already in use.";
                return false;
            }

            account = new OperatorAccount
            {
                Id = Guid.NewGuid().ToString("N"),
                UserName = userName,
                DisplayName = displayName,
                Email = string.IsNullOrEmpty(email) ? userName + "@metve.local" : email,
                PasswordHash = ComputePasswordHash(password),
                Edition = proEdition ? "MeTVe Pro Full" : "MeTVe Pro",
                Roles = proEdition ? "Administrator, Scheduler, Operator" : "Operator, Scheduler",
                Enabled = true,
                IsBuiltIn = false,
                WindowsLinked = linkWindowsUser && !string.IsNullOrEmpty(windowsUserName),
                WindowsUserName = linkWindowsUser ? windowsUserName : string.Empty,
                CreatedUtc = DateTime.UtcNow,
                LastLoginUtc = DateTime.UtcNow,
                Notes = proEdition ? "Full-version MeTVe Pro account created from sign-up." : "Standard MeTVe Pro account created from sign-up."
            };

            _snapshot.Accounts.Add(account);
            AddAudit("accounts", "Created account", account.DisplayName + " created a " + account.Edition + " account.");
            AddAlert(account.UserName, "Accounts", account.DisplayName + " signed up for " + account.Edition + ".");
            message = "Account created for " + account.DisplayName + ".";
            return true;
        }

        public static string ComputePasswordHash(string password)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password ?? string.Empty);
                byte[] hash = sha.ComputeHash(bytes);
                var builder = new StringBuilder(hash.Length * 2);
                foreach (byte value in hash)
                {
                    builder.Append(value.ToString("x2"));
                }

                return builder.ToString();
            }
        }

        private bool EnsureBuiltInAccount(string userName, string displayName, string email, string password, string edition, string roles, string notes)
        {
            var existing = _snapshot.Accounts.FirstOrDefault(a => string.Equals(a.UserName, userName, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                existing.IsBuiltIn = true;
                if (string.IsNullOrEmpty(existing.Edition))
                {
                    existing.Edition = edition;
                }

                if (string.IsNullOrEmpty(existing.Roles))
                {
                    existing.Roles = roles;
                }

                if (string.IsNullOrEmpty(existing.PasswordHash))
                {
                    existing.PasswordHash = ComputePasswordHash(password);
                }

                if (string.IsNullOrEmpty(existing.Email))
                {
                    existing.Email = email;
                }

                if (string.IsNullOrEmpty(existing.Notes))
                {
                    existing.Notes = notes;
                }

                existing.Enabled = true;
                return false;
            }

            _snapshot.Accounts.Add(new OperatorAccount
            {
                Id = Guid.NewGuid().ToString("N"),
                UserName = userName,
                DisplayName = displayName,
                Email = email,
                PasswordHash = ComputePasswordHash(password),
                Edition = edition,
                Roles = roles,
                Enabled = true,
                IsBuiltIn = true,
                WindowsLinked = false,
                WindowsUserName = string.Empty,
                CreatedUtc = DateTime.UtcNow,
                LastLoginUtc = DateTime.UtcNow.AddDays(-2),
                Notes = notes
            });
            return true;
        }

        private OperatorAccount FindByLogin(string login)
        {
            return _snapshot.Accounts.FirstOrDefault(a =>
                string.Equals(a.UserName, login, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(a.Email, login, StringComparison.OrdinalIgnoreCase));
        }

        private string BuildAvailableUserName(string seed)
        {
            string candidate = SanitizeUserName(seed);
            if (string.IsNullOrEmpty(candidate))
            {
                candidate = "windowsuser";
            }

            string baseCandidate = candidate;
            int index = 1;
            while (_snapshot.Accounts.Any(a => string.Equals(a.UserName, candidate, StringComparison.OrdinalIgnoreCase)))
            {
                index++;
                candidate = baseCandidate + index;
            }

            return candidate;
        }

        private string SanitizeUserName(string value)
        {
            var builder = new StringBuilder();
            foreach (char ch in value ?? string.Empty)
            {
                if (char.IsLetterOrDigit(ch))
                {
                    builder.Append(char.ToLowerInvariant(ch));
                }
                else if (ch == '-' || ch == '_' || ch == '.')
                {
                    builder.Append(ch);
                }
            }

            return builder.ToString();
        }

        private void TouchLogin(OperatorAccount account, string action, string detail)
        {
            account.LastLoginUtc = DateTime.UtcNow;
            AddAudit("accounts", action, detail);
            AddAlert(account.UserName, "Accounts", detail);
        }

        private void AddAudit(string user, string action, string detail)
        {
            _snapshot.AuditTrail.Insert(0, new AuditEntry
            {
                TimeUtc = DateTime.UtcNow,
                UserName = user,
                Action = action,
                Detail = detail
            });

            while (_snapshot.AuditTrail.Count > 200)
            {
                _snapshot.AuditTrail.RemoveAt(_snapshot.AuditTrail.Count - 1);
            }
        }

        private void AddAlert(string channelId, string source, string message)
        {
            _snapshot.Alerts.Insert(0, new SystemAlert
            {
                TimeUtc = DateTime.UtcNow,
                ChannelId = channelId,
                Severity = AlertSeverity.Info,
                Source = source,
                Message = message
            });

            while (_snapshot.Alerts.Count > 100)
            {
                _snapshot.Alerts.RemoveAt(_snapshot.Alerts.Count - 1);
            }
        }
    }
}
