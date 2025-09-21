using FinalBank.Context;
using FinalBank.Models;
using FinalBank.Services;
using FinalBank.Services.Abstract;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FinalBank
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var serviceProvider = new ServiceCollection()
                .AddDbContext<BankDbContext>(options =>
                    options.UseSqlServer("Data Source=LAPTOP-1QHMBOUE;Initial Catalog=BankDatabase;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True"))
                .AddScoped<IEmailService, EmailService>()
                .AddScoped<IUserService, UserService>()
                .AddScoped<IAuditService, AuditService>()
                .AddScoped<IAccountService, AccountService>()
                .AddScoped<ICardService, CardService>()
                .AddScoped<ILoanService, LoanService>()
                .BuildServiceProvider();

            Console.WriteLine("Bank Management Systemə xoş gəlmisiniz!");
            Console.WriteLine("===========================================");

            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetService<BankDbContext>();

                try
                {
                    await context.Database.EnsureCreatedAsync();
                    Console.WriteLine("Database uğurla yaradıldı/yoxlandı");

                    if (!await context.Branches.AnyAsync())
                    {
                        await SeedSampleData(context);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Database xətası: {ex.Message}");
                    Console.WriteLine("Zəhmət olmasa SQL Server-in işlədiyindən əmin olun");
                    return;
                }

                var userService = scope.ServiceProvider.GetService<IUserService>();
                var auditService = scope.ServiceProvider.GetService<IAuditService>();
                var accountService = scope.ServiceProvider.GetService<IAccountService>();
                var cardService = scope.ServiceProvider.GetService<ICardService>();
                var loanService = scope.ServiceProvider.GetService<ILoanService>();

                bool exit = false;
                while (!exit)
                {
                    Console.WriteLine("\nƏsas Menyu:");
                    Console.WriteLine("1.İstifadəçi Qeydiyyatı");
                    Console.WriteLine("2.Giriş");
                    Console.WriteLine("3.Şifrəni unutdum");
                    Console.WriteLine("4.Çıxış");
                    Console.Write("Seçiminiz: ");

                    var choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            await RegisterUser(userService);
                            break;
                        case "2":
                            await LoginUser(userService, accountService, cardService, loanService);
                            break;
                        case "3":
                            await ForgotPassword(userService);
                            break;
                        case "4":
                            exit = true;
                            Console.WriteLine("Sistemdən çıxılır...");
                            break;
                        default:
                            Console.WriteLine("Yanlış seçim! Zəhmət olmasa yenidən cəhd edin.");
                            Thread.Sleep(1500);
                            Console.Clear();
                            break;
                    }
                }
            }

            Console.WriteLine("Bank Management System bağlandı. Təşəkkürlər!");
            Console.ReadKey();

            async Task SeedSampleData(BankDbContext context)
            {
                var branch = new Branch
                {
                    BranchName = "Əsas Filial",
                    Address = "Bakı şəhəri, Nizami küçəsi 124",
                    PhoneNumber = "+994123456789",
                    BranchCode = "MAIN001",
                    OpeningDate = DateTime.Now
                };

                context.Branches.Add(branch);
                await context.SaveChangesAsync();

                Console.WriteLine("Nümunə filial məlumatları əlavə edildi");
            }

            async Task RegisterUser(IUserService userService)
            {
                Console.Clear();
                Console.WriteLine("\n=== Yeni İstifadəçi Qeydiyyatı ===");

                try
                {
                    var user = new User();

                    Console.Write("Ad: ");
                    user.Name = Console.ReadLine();

                    Console.Write("Soyad: ");
                    user.Surname = Console.ReadLine();

                    Console.Write("İstifadəçi adı: ");
                    user.Username = Console.ReadLine();

                    Console.Write("Email: ");
                    user.Email = Console.ReadLine();

                    Console.Write("Telefon: ");
                    user.PhoneNumber = Console.ReadLine();

                    Console.Write("Doğum tarixi (YYYY-MM-DD): ");
                    if (DateTime.TryParse(Console.ReadLine(), out DateTime dob))
                        user.DateOfBirth = dob;
                    else
                        user.DateOfBirth = new DateTime(1990, 1, 1);

                    Console.Write("Ünvan: ");
                    user.Address = Console.ReadLine();

                    Console.Write("Şifrə: ");
                    string password = Console.ReadLine();

                    Console.Write("Şifrə təkrarı: ");
                    string confirmPassword = Console.ReadLine();

                    if (password != confirmPassword)
                    {
                        Console.WriteLine("Şifrələr uyğun gəlmir!");
                        Thread.Sleep(1500);
                        Console.Clear();
                        return;
                    }

                    if (string.IsNullOrEmpty(user.Name) || string.IsNullOrEmpty(user.Surname) ||
                        string.IsNullOrEmpty(user.Username) || string.IsNullOrEmpty(user.Email) ||
                        string.IsNullOrEmpty(password))
                    {
                        Console.WriteLine("Bütün tələb olunan sahələri doldurun!");
                        Thread.Sleep(1500);
                        Console.Clear();
                        return;
                    }

                    var registeredUser = await userService.Register(user, password);
                    Console.WriteLine($"Qeydiyyat uğurla tamamlandı! İstifadəçi ID: {registeredUser.UserId}");
                    Console.WriteLine($"{user.Email} ünvanına OTP kodu göndərildi.");

                    Thread.Sleep(2000);
                    Console.Clear();

                    Console.WriteLine("Email ünvanınıza OTP kodu göndərildi.");
                    Console.Write("OTP kodunu daxil edin: ");
                    string otp = Console.ReadLine();

                    bool isVerified = await userService.VerifyEmail(user.Email, otp);
                    if (isVerified)
                    {
                        Console.WriteLine("Email ünvanı uğurla təsdiqləndi!");
                        Console.WriteLine("Qeydiyyat tamamlandı! İndi giriş edə bilərsiniz.");
                        Thread.Sleep(2000);
                        Console.Clear();
                    }
                    else
                    {
                        Console.WriteLine("OTP kodu yanlışdır və ya vaxtı bitib!");
                        Thread.Sleep(1500);
                        Console.Clear();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Xəta: {ex.Message}");
                    Thread.Sleep(1500);
                    Console.Clear();
                }
            }

            async Task LoginUser(IUserService userService, IAccountService accountService,
                                               ICardService cardService, ILoanService loanService)
            {
                Console.Clear();
                Console.WriteLine("\n=== İstifadəçi Girişi ===");

                try
                {
                    Console.Write("İstifadəçi adı: ");
                    string username = Console.ReadLine();

                    Console.Write("Şifrə: ");
                    string password = Console.ReadLine();

                    var user = await userService.Login(username, password);
                    Console.WriteLine($"Uğurlu giriş! Xoş gəldiniz, {user.Name} {user.Surname}");

                    Thread.Sleep(1500);
                    Console.Clear();

                    await ShowUserMenu(user, accountService, cardService, loanService);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Giriş xətası: {ex.Message}");
                    Thread.Sleep(1500);
                    Console.Clear();
                }
            }

            async Task ForgotPassword(IUserService userService)
            {
                Console.Clear();
                Console.WriteLine("\n=== Şifrə Bərpası ===");

                try
                {
                    Console.Write("Email ünvanınızı daxil edin: ");
                    string email = Console.ReadLine();

                    bool result = await userService.ForgotPassword(email);
                    if (result)
                    {
                        Console.WriteLine("Email ünvanınıza şifrə bərpa OTP kodu göndərildi.");

                        Thread.Sleep(2000);
                        Console.Clear();

                        Console.Write("OTP kodunu daxil edin: ");
                        string otp = Console.ReadLine();

                        Console.Write("Yeni şifrə: ");
                        string newPassword = Console.ReadLine();

                        Console.Write("Yeni şifrə təkrarı: ");
                        string confirmPassword = Console.ReadLine();

                        if (newPassword != confirmPassword)
                        {
                            Console.WriteLine("Şifrələr uyğun gəlmir!");
                            Thread.Sleep(1500);
                            Console.Clear();
                            return;
                        }

                        bool resetResult = await userService.ResetPassword(email, otp, newPassword);
                        if (resetResult)
                        {
                            Console.WriteLine("Şifrə uğurla yeniləndi!");
                            Thread.Sleep(1500);
                            Console.Clear();
                        }
                        else
                        {
                            Console.WriteLine("Şifrə yenilənmədi. OTP kodu yanlışdır və ya vaxtı bitib!");
                            Thread.Sleep(1500);
                            Console.Clear();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Əgər email ünvanı doğrudursa, bərpa linki göndərildi.");
                        Thread.Sleep(1500);
                        Console.Clear();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Xəta: {ex.Message}");
                    Thread.Sleep(1500);
                    Console.Clear();
                }
            }

            async Task ShowUserMenu(User user, IAccountService accountService,
                                                 ICardService cardService, ILoanService loanService)
            {
                bool backToMain = false;

                while (!backToMain)
                {
                    Console.Clear();
                    Console.WriteLine($"\n=== {user.Name} {user.Surname} - İstifadəçi Menyu ===");
                    Console.WriteLine("1. Hesablarım");
                    Console.WriteLine("2. Yeni hesab aç");
                    Console.WriteLine("3. Pul köçürmə");
                    Console.WriteLine("4. Kartlarım");
                    Console.WriteLine("5. Kreditlər");
                    Console.WriteLine("6. Profil məlumatları");
                    Console.WriteLine("7. Əsas menyuya qayıt");
                    Console.Write("Seçiminiz: ");

                    var choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            await ShowUserAccounts(user.UserId, accountService);
                            break;
                        case "2":
                            await CreateNewAccount(user.UserId, accountService);
                            break;
                        case "3":
                            await MakeTransfer(user.UserId, accountService);
                            break;
                        case "4":
                            await ShowUserCards(user.UserId, cardService);
                            break;
                        case "5":
                            await ShowUserLoans(user.UserId, loanService);
                            break;
                        case "6":
                            ShowUserProfile(user);
                            Console.WriteLine("\nDavam etmək üçün bir düyməyə basın...");
                            Console.ReadKey();
                            break;
                        case "7":
                            backToMain = true;
                            Console.WriteLine("Əsas menyuya qayıdılır...");
                            Thread.Sleep(1000);
                            Console.Clear();
                            break;
                        default:
                            Console.WriteLine("Yanlış seçim!");
                            Thread.Sleep(1000);
                            break;
                    }
                }
            }

            async Task ShowUserAccounts(int userId, IAccountService accountService)
            {
                try
                {
                    Console.Clear();
                    var accounts = await accountService.GetUserAccounts(userId);

                    Console.WriteLine("\n=== Sizin Hesablarınız ===");
                    if (accounts == null || !accounts.Any())
                    {
                        Console.WriteLine("Heç bir hesab tapılmadı.");
                        Console.WriteLine("\nDavam etmək üçün bir düyməyə basın...");
                        Console.ReadKey();
                        return;
                    }

                    foreach (var account in accounts)
                    {
                        Console.WriteLine($"\nHesab nömrəsi: {account.AccountNumber}");
                        Console.WriteLine($"Balans: {account.Balance:C}");
                        Console.WriteLine($"Hesab növü: {account.AccountType}");
                        Console.WriteLine($"Status: {(account.IsActive ? "Aktiv" : "Qeyri-aktiv")}");
                        Console.WriteLine("------------------------");
                    }

                    Console.WriteLine("\nDavam etmək üçün bir düyməyə basın...");
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Xəta: {ex.Message}");
                    Thread.Sleep(1500);
                }
            }

            async Task CreateNewAccount(int userId, IAccountService accountService)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("\n=== Yeni Hesab Açılışı ===");

                    var account = new Account
                    {
                        UserId = userId,
                        BranchId = 1,
                        OpeningDate = DateTime.Now,
                        IsActive = true
                    };

                    Console.Write("Hesab növü (Savings/Checking/Business): ");
                    account.AccountType = Console.ReadLine();

                    Console.Write("İlkin depozit məbləği: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal initialDeposit) && initialDeposit >= 0)
                    {
                        account.Balance = initialDeposit;

                        var newAccount = await accountService.CreateAccount(account);

                        Console.WriteLine($"Yeni hesab uğurla yaradıldı!");
                        Console.WriteLine($"Hesab nömrəsi: {newAccount.AccountNumber}");
                        Console.WriteLine($"İlkin balans: {initialDeposit:C}");

                        Thread.Sleep(2000);
                    }
                    else
                    {
                        Console.WriteLine("Yanlış məbləğ formatı!");
                        Thread.Sleep(1500);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Xəta: {ex.Message}");
                    Thread.Sleep(1500);
                }
            }

            async Task MakeTransfer(int userId, IAccountService accountService)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("\n=== Pul Köçürmə ===");

                    var accounts = await accountService.GetUserAccounts(userId);
                    if (accounts == null || !accounts.Any())
                    {
                        Console.WriteLine("Köçürmə üçün hesabınız yoxdur.");
                        Thread.Sleep(1500);
                        return;
                    }

                    Console.WriteLine("Sizin hesablarınız:");
                    foreach (var acc in accounts)
                    {
                        Console.WriteLine($"#{acc.AccountId} - {acc.AccountNumber} - {acc.Balance:C}");
                    }

                    Console.Write("Göndərən hesab ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int fromAccountId))
                    {
                        Console.WriteLine("Yanlış hesab ID formatı!");
                        Thread.Sleep(1500);
                        return;
                    }

                    Console.Write("Alan hesab nömrəsi: ");
                    string toAccountNumber = Console.ReadLine();

                    Console.Write("Köçürmə məbləği: ");
                    if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
                    {
                        Console.WriteLine("Yanlış məbləğ formatı!");
                        Thread.Sleep(1500);
                        return;
                    }

                    var toAccount = await accountService.GetAccountByNumber(toAccountNumber);
                    if (toAccount == null)
                    {
                        Console.WriteLine("Alan hesab tapılmadı!");
                        Thread.Sleep(1500);
                        return;
                    }

                    bool result = await accountService.Transfer(fromAccountId, toAccount.AccountId, amount);
                    if (result)
                    {
                        Console.WriteLine("Pul köçürməsi uğurla tamamlandı!");

                        var updatedAccount = await accountService.GetAccountById(fromAccountId);
                        Console.WriteLine($"Yeni balans: {updatedAccount.Balance:C}");

                        Thread.Sleep(2000);
                    }
                    else
                    {
                        Console.WriteLine("Pul köçürməsi uğursuz oldu. Kifayət qədər balans yoxdur.");
                        Thread.Sleep(1500);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Xəta: {ex.Message}");
                    Thread.Sleep(1500);
                }
            }

            async Task ShowUserCards(int userId, ICardService cardService)
            {
                try
                {
                    Console.Clear();
                    var cards = await cardService.GetUserCards(userId);

                    Console.WriteLine("\n=== Sizin Kartlarınız ===");
                    if (cards == null || !cards.Any())
                    {
                        Console.WriteLine("Heç bir kart tapılmadı.");
                        Console.WriteLine("\nDavam etmək üçün bir düyməyə basın...");
                        Console.ReadKey();
                        return;
                    }

                    foreach (var card in cards)
                    {
                        Console.WriteLine($"\nKart nömrəsi: {card.CardNumber}");
                        Console.WriteLine($"Kart sahibi: {card.CardHolderName}");
                        Console.WriteLine($"Son istifadə tarixi: {card.ExpiryDate:yyyy-MM}");
                        Console.WriteLine($"Status: {(card.IsActive ? "Aktiv" : "Bloklanıb")}");
                        Console.WriteLine("------------------------");
                    }

                    Console.WriteLine("\nDavam etmək üçün bir düyməyə basın...");
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Xəta: {ex.Message}");
                    Thread.Sleep(1500);
                }
            }

            async Task ShowUserLoans(int userId, ILoanService loanService)
            {
                try
                {
                    Console.Clear();
                    var loans = await loanService.GetUserLoans(userId);

                    Console.WriteLine("\n=== Sizin Kreditləriniz ===");
                    if (loans == null || !loans.Any())
                    {
                        Console.WriteLine("Heç bir kredit tapılmadı.");
                        Console.WriteLine("\nDavam etmək üçün bir düyməyə basın...");
                        Console.ReadKey();
                        return;
                    }

                    foreach (var loan in loans)
                    {
                        Console.WriteLine($"\nKredit məbləği: {loan.LoanAmount:C}");
                        Console.WriteLine($"Faiz dərəcəsi: {loan.InterestRate}%");
                        Console.WriteLine($"Müddət: {loan.TermMonths} ay");
                        Console.WriteLine($"Qalıq borc: {loan.RemainingBalance:C}");
                        Console.WriteLine($"Status: {loan.Status}");
                        Console.WriteLine("------------------------");
                    }

                    Console.WriteLine("\nDavam etmək üçün bir düyməyə basın...");
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Xəta: {ex.Message}");
                    Thread.Sleep(1500);
                }
            }

            void ShowUserProfile(User user)
            {
                Console.Clear();
                Console.WriteLine("\n=== Profil Məlumatları ===");
                Console.WriteLine($"Ad: {user.Name}");
                Console.WriteLine($"Soyad: {user.Surname}");
                Console.WriteLine($"İstifadəçi adı: {user.Username}");
                Console.WriteLine($"Email: {user.Email}");
                Console.WriteLine($"Telefon: {user.PhoneNumber}");
                Console.WriteLine($"Doğum tarixi: {user.DateOfBirth:yyyy-MM-dd}");
                Console.WriteLine($"Ünvan: {user.Address}");
                Console.WriteLine($"Qeydiyyat tarixi: {user.RegistrationDate:yyyy-MM-dd}");
                Console.WriteLine($"Son giriş: {user.LastLoginDate:yyyy-MM-dd HH:mm}");
                Console.WriteLine($"Email status: {(user.IsEmailVerified ? "Təsdiqlənib" : "Təsdiqlənməyib")}");
            }
        }
    }
}