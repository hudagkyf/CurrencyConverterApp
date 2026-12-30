# CurrencyConverterApp (تطبيق محول العملات)

تطبيق سطح مكتب مبني بـ **C#** و**Windows Forms** على **.NET 10** لتحويل العملات وإدارة بياناتها.

## المزايا الرئيسية
- تحويل العملات بواجهة رسومية (`Form1`, `Form2`, `.csConverterForm`).
- عرض وإدارة أسعار الصرف (`RatesForm`, `CurrencyConverterService.cs`).
- حفظ العملات المفضلة والوصول إليها (`FavoritesForm`, `FavoritesStore.cs`).
- تحليل السجل التاريخي وأرشفة العمليات (`HistoryAnalysisForm`, `CurrencyArchiveServices.cs`).
- خدمة التحقق/المصادقة (`AuthService.cs`).

## طريقة التشغيل
1. افتحي ملف `Currency ConverterApp.csproj` باستخدام **Visual Studio 2026**.
2. تأكدي من تثبيت حزمة **.NET 10 SDK**.
3. اضغطي **Build** ثم **Run** (أو `F5`).
4. إذا كان المشروع يعتمد على ملفات أسعار داخل مجلد `RatesData`، تأكدي من وجودها في مسار المشروع.

## ملاحظات
- تم رفع ملفات الكود والنماذج الأساسية دون مجلدات البناء المؤقتة (`bin`, `obj`, `.vs`) وملفات الإعدادات المحلية (`.csproj.user`).
