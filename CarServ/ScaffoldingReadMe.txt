# CarServ – Avtomobil Servis və Sifariş Sistemi

![C#](https://img.shields.io/badge/C%23-239120?logo=c-sharp&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET%208-512BD4?logo=.net&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/EF%20Core-512BD4?logo=entity-framework&logoColor=white)
![Autofac](https://img.shields.io/badge/Autofac-178600?logo=autofac&logoColor=white)
![JWT + Cookie Auth](https://img.shields.io/badge/Auth-JWT%20%2B%20Cookie-blue)
![Bootstrap 5](https://img.shields.io/badge/Bootstrap%205-7952AD?logo=bootstrap&logoColor=white)
![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)

Tam funksional, müasir texnologiyalarla qurulmuş **avtomobil servisi idarəetmə sistemi**. İstifadəçilər xidmət seçib onlayn sifariş verə bilir, admin paneldən isə bütün əməliyyatları idarə etmək mümkündür.

## Xüsusiyyətlər

- Kullanıcı üçün gözəl və responsiv ana səhifə  
- Xidmətlərin kateqoriyalara bölünməsi (Tab sistemi)  
- Onlayn sifariş (Booking) sistemi  
- Admin paneli (Area: Admin) – tam ayrı giriş  
- Ayrı User Login və Admin Login səhifələri  
- JWT + Cookie Authentication (hibrid)  
- Rol əsaslı giriş (User / Admin)  
- Şifrəni unutdum → Email ilə kod göndərilməsi → şifrə sıfırlama  
- Session + Token ilə istifadəçi məlumatlarının saxlanması  
- Autofac ilə Dependency Injection  
- Layered Architecture (Entities → DTOs → Business → API/Web)  
- Hazır scaffolding ilə Admin panel (CRUD əməliyyatları)

## Texnologiyalar

| Layer             | Texnologiya                              |
|-------------------|------------------------------------------|
| Framework         | .NET 8.0 (LTS)                           |
| ORM               | Entity Framework Core                    |
| DI Container      | Autofac + Microsoft DI                   |
| Authentication    | JWT + Cookie Authentication             |
| Frontend          | Razor Pages, Bootstrap 5, jQuery, Toastr |
| Architecture      | Clean Layered Architecture              |
| Verilənlər bazası| SQL Server (Code First)                  |

## Quraşdırma (Installation)

### 1. Layihəni klonla

```bash
git clone https://github.com/istifadeci/CarServ.git
cd CarServ