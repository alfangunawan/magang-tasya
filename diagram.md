# Class Diagram — `Persada.Pmo.ManagedService.Core`

Analisis struktur dan relasi antar class pada project `Persada.Pmo.ManagedService.Core`.
Karena jumlah class besar (±120 file), diagram dipecah menjadi beberapa view yang saling melengkapi:

1. [Arsitektur Aplikasi & Dependency Injection](#1-arsitektur-aplikasi--dependency-injection) — alur dependency antar layer (Handlers → Repository / Services → Clients / Options).
2. [Domain Entities & Asosiasi](#2-domain-entities--asosiasi) — entitas domain dan relasi foreign-key.
3. [Interface, Inheritance & Type Handlers](#3-interface-inheritance--type-handlers) — implementasi `IError`, `IDocument`, `SqlMapper.TypeHandler<T>`, `ClassMap<T>`.

> **Catatan pola arsitektur:** proyek memakai gaya *layered / lightweight CQRS-ish*: `Handler` (business/application layer) → `Repository` (Dapper, satu `partial class` yang dipecah per fitur) → PostgreSQL. `Service` bersifat stateless (kriptografi, PDF/XLSX report, object storage, QR). Entitas domain saling terhubung lewat **foreign-key by value (Guid/string Id)**, bukan navigation property, sehingga relasinya adalah **asosiasi** bukan komposisi objek.

---

## 1. Arsitektur Aplikasi & Dependency Injection

```mermaid
classDiagram
    direction LR

    class ConfigureService {
        <<static>>
        +AddCoreServices(services) IServiceCollection
        +AddDapper(services, config) IServiceCollection
        +AddRepository(services) IServiceCollection
        +AddMediaPipeline(services, config) IServiceCollection
    }

    class SiteHandler {
        <<sealed>>
        -ILogger _logger
        -Repository _repository
    }
    class TaskHandler {
        <<sealed>>
        -Repository _repository
    }
    class PreventiveMaintenanceHandler {
        <<sealed>>
        -Repository _repository
    }
    class IspAcquisitionHandler {
        <<sealed>>
        -Repository _repository
    }
    class LastMileHandler {
        <<sealed>>
        -Repository _repository
    }
    class SiteKeyCheckoutHandler {
        <<sealed>>
        -Repository _repository
    }
    class SiteSmartLockTokenCheckoutHandler {
        <<sealed>>
        -Repository _repository
    }
    class SitePermitHandler {
        <<sealed>>
        -Repository _repository
        -QRCodeService _qRCodeService
    }
    class UserAccountHandler {
        <<sealed>>
        -Repository _repository
        -CryptographyService _cryptography
    }

    class Repository {
        <<sealed partial>>
        -NpgsqlDataSource _dataSource
        +Schema string
        +Table(table, alias) string
        +Column(column, alias) string
        +TestConnectionAsync() Task
    }

    class CryptographyService {
        <<sealed>>
        +HashPassword(raw) string
        +VerifyPassword(raw, hash) bool
    }
    class QRCodeService {
        <<sealed>>
        -IConfiguration _configuration
    }
    class ObjectStorageService {
        <<sealed>>
        +UploadImageFileAsync(req, minio, bucket) Task
    }
    class ImageProcessingService {
        <<sealed>>
    }
    class CsvParseService {
        <<sealed>>
    }
    class ReportService {
        <<sealed>>
        +GenerateDeviceAuditReport(audits) bytes
    }
    class AuditIspAcquisitionReportService {
        <<sealed>>
        +GenerateDeviceAuditReport(audits) bytes
    }
    class PreventiveMaintenanceXlsxReportService {
        <<sealed>>
        +GenerateMatrixReport(pmPerTask, checklists) bytes
    }
    class PermitDocumentPdfService {
        <<sealed>>
        -IConfiguration _configuration
        -QRCodeService _qRCodeService
    }
    class PreventiveMaintenancePdfReportService {
        <<sealed>>
        -IConfiguration _configuration
        -HttpClient _http
    }

    class ManagedServiceMinioClient {
        <<sealed>>
        +IMinioClient Client
    }
    class IspAcquisitionMinioClient {
        <<sealed>>
        +IMinioClient Client
    }
    class FtthMinioClient {
        <<sealed>>
        +IMinioClient Client
    }
    class S3Options {
        <<sealed>>
    }
    class S3BucketOptions {
        <<sealed>>
    }

    ConfigureService ..> SiteHandler : registers Scoped
    ConfigureService ..> Repository : registers Scoped
    ConfigureService ..> CryptographyService : registers Singleton
    ConfigureService ..> ManagedServiceMinioClient : registers
    ConfigureService ..> ObjectStorageService : registers

    SiteHandler --> Repository
    TaskHandler --> Repository
    PreventiveMaintenanceHandler --> Repository
    IspAcquisitionHandler --> Repository
    LastMileHandler --> Repository
    SiteKeyCheckoutHandler --> Repository
    SiteSmartLockTokenCheckoutHandler --> Repository
    SitePermitHandler --> Repository
    UserAccountHandler --> Repository

    SitePermitHandler --> QRCodeService
    UserAccountHandler --> CryptographyService
    PermitDocumentPdfService --> QRCodeService

    ObjectStorageService ..> ManagedServiceMinioClient : uses IMinioClient
    ObjectStorageService ..> IspAcquisitionMinioClient : uses IMinioClient
    ObjectStorageService ..> FtthMinioClient : uses IMinioClient

    ManagedServiceMinioClient ..> S3Options : IOptions
    IspAcquisitionMinioClient ..> S3Options : IOptions
    FtthMinioClient ..> S3Options : IOptions
    S3Options *-- S3BucketOptions : buckets
```

> `Repository` adalah satu `sealed partial class` yang dipecah ke banyak file: `Repository.Base`, `.Site`, `.Task`, `.PreventiveMaintenance`, `.IspAcquisition`, `.LastMile`, `.Cluster`, `.SitePermit`, `.SiteKeyCheckout`, `.SiteSmartLockTokenCheckout`, `.UserAccount`.

---

## 2. Domain Entities & Asosiasi

Relasi antar entitas dilakukan melalui **foreign key by value** (`Guid` / `string` Id). Panah `-->` diberi label nama field FK-nya. Tanda `n` = nullable, `[]` = array (ditulis di catatan agar sintaks tetap valid).

```mermaid
classDiagram
    direction TB

    class Cluster {
        <<sealed>>
        +string Id
        +string Name
        +string Region
    }
    class Site {
        <<sealed>>
        +string Id
        +string Name
        +string SiteCategory
        +string Status
        +Point ExactCoordinate
        +string ClusterId
    }
    class SiteTeam {
        <<sealed>>
        +Guid Id
        +string SiteId
        +Guid SiteManager
        +Guid OpsLeader
        +Guid Spv
        +Guid Fm1
        +Guid Fm2
    }
    class UserAccount {
        <<sealed>>
        +Guid Id
        +string Email
        +string Role
        +string AccessGroups
        +string Permissions
        +Guid RefId
    }

    class PolymorphicTask {
        <<sealed>>
        +Guid Id
        +string TaskType
        +string SiteId
        +Guid IspAcquisitionAreaId
        +Guid AssignedBy
        +Guid AssignedTo
    }
    class PreventiveMaintenance {
        <<sealed>>
        +Guid Id
        +Guid TaskId
        +string SiteId
        +JsonElement MaintenanceDetails
        +Guid CreatedBy
    }
    class PmChecklist {
        <<sealed>>
        +Guid Id
        +string ScopeSection
        +string MaintenanceScopes
        +int MaintenanceCycle
        +Guid StepReferenceId
    }
    class LastMile {
        <<sealed>>
        +Guid Id
        +Guid TaskId
        +Guid DeviceAuditId
        +Point HomePassCoordinate
        +Guid CreatedBy
    }

    class IspAcquisition {
        <<sealed>>
        +Guid Id
        +string IspName
        +bool IsActive
    }
    class IspAcquisitionArea {
        <<sealed>>
        +Guid Id
        +string Name
        +Point ExactCoordinate
        +Guid IspAcquisitionId
    }
    class IspAcquisitionDeviceAudit {
        <<sealed>>
        +Guid Id
        +Guid TaskId
        +Guid IspAcquisitionAreaId
        +string DeviceCategory
        +Guid DependencyIds
    }

    class SitePermit {
        <<sealed>>
        +Guid Id
        +Guid ApplicantId
        +string PermitNumber
        +Guid ApprovalLine
        +string SiteId
    }
    class SitePermitApplicant {
        <<sealed>>
        +Guid Id
        +string FullName
        +string Nik
    }
    class SitePermitApprovalSchema {
        <<sealed>>
        +Guid Id
        +string PermitCategory
        +Guid ApprovalLine
    }
    class SiteKeyCheckout {
        <<sealed>>
        +Guid Id
        +string SiteId
        +Guid PermitId
        +Guid SiteCoordinators
    }
    class SiteSmartLockTokenCheckout {
        <<sealed>>
        +Guid Id
        +string SiteId
        +Guid PermitId
    }

    Site --> Cluster : ClusterId
    SiteTeam --> Site : SiteId
    SiteTeam ..> UserAccount : SiteManager, OpsLeader, Spv, Fm1, Fm2

    PolymorphicTask --> Site : SiteId
    PolymorphicTask --> IspAcquisitionArea : IspAcquisitionAreaId
    PolymorphicTask ..> UserAccount : AssignedBy, AssignedTo

    PreventiveMaintenance --> PolymorphicTask : TaskId
    PreventiveMaintenance --> Site : SiteId
    PreventiveMaintenance ..> UserAccount : CreatedBy

    LastMile --> PolymorphicTask : TaskId
    LastMile --> IspAcquisitionDeviceAudit : DeviceAuditId
    LastMile ..> UserAccount : CreatedBy

    IspAcquisitionArea --> IspAcquisition : IspAcquisitionId
    IspAcquisitionDeviceAudit --> PolymorphicTask : TaskId
    IspAcquisitionDeviceAudit --> IspAcquisitionArea : IspAcquisitionAreaId
    IspAcquisitionDeviceAudit --> IspAcquisitionDeviceAudit : DependencyIds self-ref

    PmChecklist --> PmChecklist : StepReferenceId self-ref

    SitePermit --> SitePermitApplicant : ApplicantId
    SitePermit --> Site : SiteId
    SitePermit ..> UserAccount : ApprovalLine
    SitePermit ..> SitePermitApprovalSchema : PermitCategory
    SiteKeyCheckout --> Site : SiteId
    SiteKeyCheckout --> SitePermit : PermitId
    SiteSmartLockTokenCheckout --> Site : SiteId
    SiteSmartLockTokenCheckout --> SitePermit : PermitId
```

---

## 3. Interface, Inheritance & Type Handlers

Menunjukkan **interface implementation** dan **inheritance** yang ada di project (`IError`, `IDocument` dari QuestPDF, `SqlMapper.TypeHandler<T>` dari Dapper, `ClassMap<T>` dari CsvHelper).

```mermaid
classDiagram
    direction LR

    class IError {
        <<interface>>
        +Code string
        +Message string
    }
    class AuthenticationError {
        <<sealed>>
    }
    class BadRequestError {
        <<sealed>>
    }
    class NotFoundError {
        <<sealed>>
    }
    class InternalServerError {
        <<sealed>>
    }
    class MultipartContentTypeError {
        <<sealed>>
    }
    IError <|.. AuthenticationError
    IError <|.. BadRequestError
    IError <|.. NotFoundError
    IError <|.. InternalServerError
    IError <|.. MultipartContentTypeError

    class IDocument {
        <<interface>>
    }
    class PermitPdfDocument {
        <<sealed>>
        -SitePermitDetailDto _sitePermitDetail
        -bytes _qrCodeBytes
    }
    class PmPdfReportDocument {
        <<sealed>>
        -TaskDetailDto _taskDetail
        -PmSectionDto _pmSections
    }
    IDocument <|.. PermitPdfDocument
    IDocument <|.. PmPdfReportDocument
    PermitDocumentPdfService ..> PermitPdfDocument : builds
    PreventiveMaintenancePdfReportService ..> PmPdfReportDocument : builds

    class TypeHandler {
        <<abstract Dapper>>
    }
    class PointTypeHandler {
        <<sealed>>
    }
    class DateOnlyTypeHandler {
        <<sealed>>
    }
    class JsonElementTypeHandler {
        <<sealed>>
    }
    TypeHandler <|-- PointTypeHandler
    TypeHandler <|-- DateOnlyTypeHandler
    TypeHandler <|-- JsonElementTypeHandler

    class ClassMap {
        <<abstract CsvHelper>>
    }
    class SiteParseObjectMap {
        <<sealed>>
    }
    class MasterSiteParseObjectMap {
        <<sealed>>
    }
    class UserParseObjectMap {
        <<sealed>>
    }
    class PmChecklistParseObjectMap {
        <<sealed>>
    }
    ClassMap <|-- SiteParseObjectMap
    ClassMap <|-- MasterSiteParseObjectMap
    ClassMap <|-- UserParseObjectMap
    ClassMap <|-- PmChecklistParseObjectMap
```

---

## Ringkasan Relasi

| Jenis Relasi | Notasi Mermaid | Contoh di project |
|---|---|---|
| **Interface implementation** | `IError <\|.. NotFoundError` | Semua `*Error` mengimplementasi `IError`; `PermitPdfDocument`/`PmPdfReportDocument` → `IDocument` |
| **Inheritance** | `TypeHandler <\|-- PointTypeHandler` | `PointTypeHandler`/`DateOnlyTypeHandler`/`JsonElementTypeHandler` → `SqlMapper.TypeHandler<T>`; `*ParseObjectMap` → `ClassMap<T>` |
| **Composition** | `S3Options *-- S3BucketOptions` | `S3Options` memiliki konfigurasi bucket |
| **Dependency (DI)** | `SiteHandler --> Repository` | Semua Handler bergantung pada `Repository`; `SitePermitHandler`→`QRCodeService`; `UserAccountHandler`→`CryptographyService`; `PermitDocumentPdfService`→`QRCodeService` |
| **Association (FK by value)** | `PolymorphicTask --> Site : SiteId` | Entitas domain terhubung lewat Id (Guid/string), bukan navigation property |

### Observasi arsitektur
- **`Repository` adalah satu `sealed partial class`** yang dipecah ke banyak file per fitur (Site, Task, PM, dst.) — bukan hierarki class. Semua Handler menyuntik instance `Repository` yang sama.
- **Handler = application/business layer**, mengembalikan `Either<IError, Success>` (pola functional error handling dari `AliasTopan.EitherPattern`).
- **Service bersifat stateless & Singleton**; Handler & Repository bersifat **Scoped**.
- **Entitas tidak punya navigation property** — join dilakukan di query SQL Dapper, sehingga relasi antar entitas murni berbasis foreign-key Id.
- **`ConfigureService`** berperan sebagai composition root (registrasi DI, Dapper type handlers, Minio clients, media pipeline).
