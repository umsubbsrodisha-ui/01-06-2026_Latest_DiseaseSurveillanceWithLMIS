

//One caution: because your Notification table has a unique index on CaseRecordId + Type, 
//SendFacilityNotification and then SendNotification may conflict if both insert NewCase. 
//If you get duplicate-key error, we’ll adjust service to reuse existing notification instead of inserting twice.
using MediatR;
using Surveillance.Application.Features.Dashboard.Notifications;
using Surveillance.Application.Interfaces.Repositories;
using Surveillance.Application.Interfaces.Services;
using Surveillance.Domain.Entities;
using Surveillance.Domain.Enums;
using System.Text.RegularExpressions;

namespace Surveillance.Application.Features.Cases.Commands
{
    public class CreateCaseHandler : IRequestHandler<CreateCaseCommand, int>
    {
        private readonly IRepository _repository;
        private readonly INotificationService _notificationService;
        private readonly IMediator _mediator;

        public CreateCaseHandler(
            IRepository repository,
            INotificationService notificationService,
            IMediator mediator)
        {
            _repository = repository;
            _notificationService = notificationService;
            _mediator = mediator;
        }

        public async Task<int> Handle(
            CreateCaseCommand request,
            CancellationToken cancellationToken)
        {
            ValidateRequest(request);

            var disease = await _repository.GetDiseaseByIdAsync(
                request.DiseaseId);

            if (disease == null)
                throw new Exception("Selected disease was not found.");

            request.DiseaseName = disease.Name;

            var caseRecord = new CaseRecord
            {
                PatientName = request.PatientName.Trim(),
                Phone = request.Phone.Trim(),

                DiseaseId = disease.Id,
                DiseaseName = disease.Name,

                DateOfBirth = request.DateOfBirth,
            

                AddressOfPatient = request.AddressOfPatient.Trim(),

                OnsetDate = DateTime.SpecifyKind(
                    request.OnsetDate,
                    DateTimeKind.Utc),

                DateReported = DateTime.SpecifyKind(
                    request.DateReported,
                    DateTimeKind.Utc),

                CreatedDate = DateTime.UtcNow,

                IsCommunicable = disease.IsNotifiable,

                Status = CaseStatus.Suspected,

                FacilityId = request.FacilityId,

                UserId = request.UserId
            };

            await _repository.AddCaseAsync(
                caseRecord,
                request.SymptomIds,
                request.SampleTypeIds,
                request.LabTestIds);

            if (caseRecord.IsCommunicable)
            {
                await _notificationService.SendFacilityNotification(
                    caseRecord.Id,
                    caseRecord.FacilityId,
                    NotificationType.NewCase,
                    "LT",
                    "MB",
                    "MO");

                await _notificationService.SendNotification(
                    caseRecord.Id,
                    NotificationType.NewCase);
            }

            await _mediator.Publish(
                new DashboardDataRefreshed(),
                cancellationToken);

            return caseRecord.Id;
        }

        private static void ValidateRequest(CreateCaseCommand request)
        {
            if (string.IsNullOrWhiteSpace(request.PatientName))
                throw new Exception("Patient name is required.");

            if (request.PatientName.Length > 100)
                throw new Exception("Patient name cannot exceed 100 characters.");

            if (string.IsNullOrWhiteSpace(request.Phone))
                throw new Exception("Phone number is required.");

            if (!Regex.IsMatch(request.Phone, @"^[6-9]\d{9}$"))
                throw new Exception("Enter a valid 10-digit mobile number.");

            if (request.DateOfBirth == null)
                throw new Exception("Date of birth is required.");

            if (request.DateOfBirth.Value.Date > DateTime.Today)
                throw new Exception("Date of birth cannot be in the future.");

        

            if (request.DiseaseId <= 0)
                throw new Exception("Please select a disease.");

            if (string.IsNullOrWhiteSpace(request.AddressOfPatient))
                throw new Exception("Patient address is required.");

            if (request.AddressOfPatient.Length > 300)
                throw new Exception("Address cannot exceed 300 characters.");

            if (request.OnsetDate.Date > DateTime.Today)
                throw new Exception("Symptom start date cannot be in the future.");

            if (request.DateReported.Date > DateTime.Today)
                throw new Exception("Date reported cannot be in the future.");

            if (request.OnsetDate.Date > request.DateReported.Date)
                throw new Exception("Symptom start date cannot be after reported date.");

            if (request.FacilityId <= 0)
                throw new Exception("Facility is required.");

            if (string.IsNullOrWhiteSpace(request.UserId))
                throw new Exception("User is required.");

            if (request.SymptomIds == null || !request.SymptomIds.Any())
                throw new Exception("Please select at least one symptom.");

            if (request.SampleTypeIds == null || !request.SampleTypeIds.Any())
                throw new Exception("Please select at least one sample type.");

            if (request.LabTestIds == null || !request.LabTestIds.Any())
                throw new Exception("Please select at least one lab test.");
        }
    }
}


































//using MediatR;
//using Surveillance.Application.Features.Dashboard.Notifications;
//using Surveillance.Application.Interfaces.Repositories;
//using Surveillance.Application.Interfaces.Services;
//using Surveillance.Domain.Entities;
//using Surveillance.Domain.Enums;

//namespace Surveillance.Application.Features.Cases.Commands
//{
//    public class CreateCaseHandler : IRequestHandler<CreateCaseCommand, int>
//    {
//        private readonly IRepository _repository;
//        private readonly INotificationService _notificationService;
//        private readonly IMediator _mediator;

//        public CreateCaseHandler(
//            IRepository repository,
//            INotificationService notificationService,
//            IMediator mediator)
//        {
//            _repository = repository;
//            _notificationService = notificationService;
//            _mediator = mediator;
//        }

//        public async Task<int> Handle(
//            CreateCaseCommand request,
//            CancellationToken cancellationToken)
//        {
//            var disease = await _repository.GetDiseaseByIdAsync(
//                request.DiseaseId);

//            if (disease == null)
//                throw new Exception("Selected disease was not found.");

//            request.DiseaseName = disease.Name;

//            var caseRecord = new CaseRecord
//            {
//                PatientName = request.PatientName,
//                Phone = request.Phone,

//                DiseaseId = disease.Id,
//                DiseaseName = disease.Name,

//                DateOfBirth = request.DateOfBirth,
//                Age = request.Age,

//                AddressOfPatient = request.AddressOfPatient,

//                OnsetDate = DateTime.SpecifyKind(
//                    request.OnsetDate,
//                    DateTimeKind.Utc),

//                DateReported = DateTime.SpecifyKind(
//                    request.DateReported,
//                    DateTimeKind.Utc),

//                CreatedDate = DateTime.UtcNow,

//                IsCommunicable = disease.IsNotifiable,

//                Status = CaseStatus.Suspected,

//                FacilityId = request.FacilityId,

//                UserId = request.UserId
//            };

//            await _repository.AddCaseAsync(
//                caseRecord,
//                request.SymptomIds,
//                request.SampleTypeIds,
//                request.LabTestIds);

//            if (caseRecord.IsCommunicable)
//            {
//                await _notificationService.SendFacilityNotification(
//                    caseRecord.Id,
//                    caseRecord.FacilityId,
//                    NotificationType.NewCase,
//                    "LT",
//                    "MB",
//                    "MO");

//                await _notificationService.SendNotification(
//                    caseRecord.Id,
//                    NotificationType.NewCase);
//            }

//            await _mediator.Publish(
//                new DashboardDataRefreshed(),
//                cancellationToken);

//            return caseRecord.Id;
//        }
//    }
//}


































//using MediatR;
//using Surveillance.Application.Features.Dashboard.Notifications;
//using Surveillance.Application.Interfaces.Repositories;
//using Surveillance.Application.Interfaces.Services;
//using Surveillance.Domain.Entities;
//using Surveillance.Domain.Enums;

//namespace Surveillance.Application.Features.Cases.Commands
//{
//    public class CreateCaseHandler : IRequestHandler<CreateCaseCommand, int>
//    {
//        private readonly IRepository _repository;
//        private readonly INotificationService _notificationService;
//        private readonly IMediator _mediator;

//        private static readonly List<string> OutbreakDiseases = new()
//        {
//            "Dengue", "Malaria", "Chikungunya", "Zika Virus Disease", "COVID-19",
//            "Influenza (ILI/SARI)", "Tuberculosis", "Measles", "Rubella",
//            "Varicella (Chickenpox)", "Mumps", "Diphtheria",
//            "Pertussis (Whooping Cough)", "Acute Flaccid Paralysis (Polio)",
//            "Meningitis", "AES/JE", "Cholera", "ADD", "Typhoid",
//            "Hepatitis A & E", "Hepatitis B", "Hepatitis C", "Leptospirosis",
//            "Scrub Typhus", "Rabies", "Tetanus", "Plague", "Anthrax",
//            "Brucellosis", "Kala-azar", "Filariasis", "Leprosy", "HIV/AIDS", "HFMD"
//        };

//        public CreateCaseHandler(
//            IRepository repository,
//            INotificationService notificationService,
//            IMediator mediator)
//        {
//            _repository = repository;
//            _notificationService = notificationService;
//            _mediator = mediator;
//        }

//        public async Task<int> Handle(
//            CreateCaseCommand request,
//            CancellationToken cancellationToken)
//        {
//            bool isCommunicable = OutbreakDiseases.Any(d =>
//                d.Equals(request.DiseaseName, StringComparison.OrdinalIgnoreCase));

//            var caseRecord = new CaseRecord
//            {
//                PatientName = request.PatientName,
//                Phone = request.Phone,
//                DiseaseName = request.DiseaseName,
//                AddressOfPatient = request.AddressOfPatient,
//                OnsetDate = DateTime.SpecifyKind(request.OnsetDate, DateTimeKind.Utc),
//                DateReported = DateTime.SpecifyKind(request.DateReported, DateTimeKind.Utc),
//                CreatedDate = DateTime.UtcNow,
//                IsCommunicable = isCommunicable,
//                Status = CaseStatus.Suspected,
//                FacilityId = request.FacilityId,
//                UserId = request.UserId
//            };

//            await _repository.AddCaseAsync(
//                caseRecord,
//                request.SymptomIds,
//                request.SampleTypeIds,
//                request.LabTestIds);

//            if (caseRecord.IsCommunicable)
//            {
//                await _notificationService.SendFacilityNotification(
//                    caseRecord.Id,
//                    caseRecord.FacilityId,
//                    NotificationType.NewCase,
//                    "LT",
//                    "MB",
//                    "MO");

//                await _notificationService.SendNotification(
//                    caseRecord.Id,
//                    NotificationType.NewCase);
//            }

//            await _mediator.Publish(
//                new DashboardDataRefreshed(),
//                cancellationToken);

//            return caseRecord.Id;
//        }
//    }
//}








































//using MediatR;
//using Surveillance.Application.Features.Dashboard.Notifications;
//using Surveillance.Application.Interfaces.Repositories;
//using Surveillance.Application.Interfaces.Services;
//using Surveillance.Domain.Entities;
//using Surveillance.Domain.Enums;

//namespace Surveillance.Application.Features.Cases.Commands
//{





//        public class CreateCaseHandler : IRequestHandler<CreateCaseCommand, int>
//        {
//            private readonly IRepository _repository;
//            private readonly INotificationService _notificationService;
//            private readonly IMediator _mediator;

//            private static readonly List<string> OutbreakDiseases = new()
//        {
//            "Dengue", "Malaria", "Chikungunya", "Zika Virus Disease", "COVID-19",
//            "Influenza (ILI/SARI)", "Tuberculosis", "Measles", "Rubella",
//            "Varicella (Chickenpox)", "Mumps", "Diphtheria",
//            "Pertussis (Whooping Cough)", "Acute Flaccid Paralysis (Polio)",
//            "Meningitis", "AES/JE", "Cholera", "ADD", "Typhoid",
//            "Hepatitis A & E", "Hepatitis B", "Hepatitis C", "Leptospirosis",
//            "Scrub Typhus", "Rabies", "Tetanus", "Plague", "Anthrax",
//            "Brucellosis", "Kala-azar", "Filariasis", "Leprosy", "HIV/AIDS", "HFMD"
//        };

//            public CreateCaseHandler(
//                IRepository repository,
//                INotificationService notificationService,
//                IMediator mediator)
//            {
//                _repository = repository;
//                _notificationService = notificationService;
//                _mediator = mediator;
//            }

//            public async Task<int> Handle(
//                CreateCaseCommand request,
//                CancellationToken cancellationToken)
//            {
//                bool isCommunicable = OutbreakDiseases.Any(d =>
//                    d.Equals(request.DiseaseName, StringComparison.OrdinalIgnoreCase));

//                var caseRecord = new CaseRecord
//                {
//                    PatientName = request.PatientName,
//                    Phone = request.Phone,
//                    DiseaseName = request.DiseaseName,
//                    AddressOfPatient = request.AddressOfPatient,
//                    OnsetDate = DateTime.SpecifyKind(request.OnsetDate, DateTimeKind.Utc),
//                    DateReported = DateTime.SpecifyKind(request.DateReported, DateTimeKind.Utc),
//                    CreatedDate = DateTime.UtcNow,
//                    IsCommunicable = isCommunicable,
//                    Status = CaseStatus.Suspected,
//                    FacilityId = request.FacilityId,
//                    UserId = request.UserId
//                };

//                await _repository.AddCaseAsync(
//                    caseRecord,
//                    request.SymptomIds,
//                    request.SampleTypeIds,
//                    request.LabTestIds);

//                if (caseRecord.IsCommunicable)
//                {

//                await _notificationService.SendFacilityNotification(
//    caseRecord.Id,
//    caseRecord.FacilityId,
//    NotificationType.NewCase,
//    "LT",
//    "MB",
//    "MO");
//                await _notificationService.SendNotification(
//                        caseRecord.Id,
//                        NotificationType.NewCase);
//                }

//                await _mediator.Publish(
//                    new DashboardDataRefreshed(),
//                    cancellationToken);

//                return caseRecord.Id;
//            }
//        }











//public class CreateCaseHandler : IRequestHandler<CreateCaseCommand, int>
//{
//    private readonly IRepository _repository;
//    private readonly INotificationService _notificationService;
//    private readonly IMediator _mediator;

//    private static readonly List<string> OutbreakDiseases = new()
//    {
//        "Dengue","Malaria","Chikungunya","Zika Virus Disease","COVID-19",
//        "Influenza (ILI/SARI)","Tuberculosis","Measles","Rubella",
//        "Varicella (Chickenpox)","Mumps","Diphtheria",
//        "Pertussis (Whooping Cough)","Acute Flaccid Paralysis (Polio)",
//        "Meningitis","AES/JE","Cholera","ADD","Typhoid",
//        "Hepatitis A & E","Hepatitis B","Hepatitis C","Leptospirosis",
//        "Scrub Typhus","Rabies","Tetanus","Plague","Anthrax","Brucellosis",
//        "Kala-azar","Filariasis","Leprosy","HIV/AIDS","HFMD"
//    };

//    public CreateCaseHandler(
//        IRepository repository,
//        INotificationService notificationService,
//        IMediator mediator)
//    {
//        _repository = repository;
//        _notificationService = notificationService;
//        _mediator = mediator;
//    }

//    public async Task<int> Handle(CreateCaseCommand request, CancellationToken cancellationToken)
//    {
//        bool isCommunicable = OutbreakDiseases
//            .Any(d => d.Equals(request.DiseaseName, StringComparison.OrdinalIgnoreCase));

//        var caseRecord = new CaseRecord
//        {
//            PatientName = request.PatientName,
//            Phone = request.Phone,
//            DiseaseName = request.DiseaseName,
//            Symptoms = request.Symptoms,
//            AddressOfPatient = request.AddressOfPatient,
//            OnsetDate = DateTime.SpecifyKind(request.OnsetDate, DateTimeKind.Utc),
//            DateReported = DateTime.SpecifyKind(request.DateReported, DateTimeKind.Utc),
//            CreatedDate = DateTime.UtcNow,
//            IsCommunicable = isCommunicable,
//            Status = CaseStatus.Suspected,
//            FacilityId = request.FacilityId,
//            UserId = request.UserId
//        };

//        await _repository.AddCaseAsync(caseRecord);

//        if (caseRecord.IsCommunicable)
//        {
//            await _notificationService.SendNotification(
//                caseRecord.Id,
//                NotificationType.NewCase);
//        }

//        await _mediator.Publish(new DashboardDataRefreshed(), cancellationToken);

//        return caseRecord.Id;
//    }
//}
