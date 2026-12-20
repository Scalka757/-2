# Лабораторная №6 — «Больница» (C#, многоуровневая архитектура)

Требуется: Windows, .NET 8 SDK (Visual Studio 2022 или `dotnet`).
Запуск: открыть `HospitalApp.sln` → стартовый проект **Presentation** → F5
(или `dotnet run --project Presentation`). Файл данных `hospital.json` создаётся рядом с exe
и при первом запуске заполняется отделениями, врачами и медсёстрами.

## Структура решения
| Проект | Уровень | Содержимое |
|---|---|---|
| BusinessObjects | Business Layer | BusinessObject, BusinessRule, Person, Patient, Doctor, Nurse, Department, Prescription (Injection, Tablet, DiagnosticProcedure, PreventiveProcedure), Treatment, MedicalRecord (ЭМК), DischargeSummary (эпикриз) |
| DataLayer | Data Access Layer | DAO-паттерн: IPatientDao, IStaffDao, IDepartmentDao, IMedicalRecordDao и реализации; хранение в JSON (JsonStore) |
| ServiceLayer | Service Layer | HospitalService — фасад/репозиторий, единственная точка входа для GUI |
| Presentation | Presentation Layer | WinForms: MainForm, AdmitForm, AssignForm, PrescriptionForm, ExecuteForm |

## Сценарий работы
1. «Госпитализировать» — ввод данных пациента, первичный осмотр дежурным врачом, создание ЭМК.
2. «Направить в отделение» — выбор отделения и закрепление лечащего врача.
3. «Добавить назначение» — инъекция (кол-во), таблетки (дозировка, дни), диагностика, профилактика.
4. «Выполнить назначение» — медикаментозные выполняет медсестра, остальные — врач; запись попадает в журнал ЭМК.
5. «Выписать пациента» — формируется выписной эпикриз (можно сохранить в .txt).

## Как работает валидация (вопрос из задания)
`BusinessRule` хранит имя свойства и текст ошибки. `BusinessObject` — абстрактный базовый класс со
списком нарушенных правил. Наследник реализует `Validate()`: проверяет свои поля и для каждого
нарушения вызывает `AddRule(new BusinessRule(...))`. Свойство `IsValid` очищает список, вызывает
`Validate()` и возвращает `true`, если нарушений нет; `GetErrors()` возвращает их текст для
показа пользователю. Валидацию вызывают формы и сервис перед сохранением.
