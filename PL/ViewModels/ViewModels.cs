using DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace PL.ViewModels
{
    // ── Member ViewModels (same as Session 3) ─────────────────────────────────

    public class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Name Is Required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone Number Is Required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be a valid Egyptian mobile number")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Building Number Is Required")]
        [Range(1, 9000, ErrorMessage = "Building Number must be greater than 0")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "City Is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Street Is Required")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 150 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters, numbers, and spaces")]
        public string Street { get; set; } = default!;

        [Required(ErrorMessage = "Health record is required")]
        public HealthRecordViewModel HealthRecordViewModel { get; set; } = default!;
    }

    public class MemberToUpdateViewModel
    {
        public string? Name  { get; set; }
        public string? Photo { get; set; }

        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone Number Is Required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be a valid Egyptian mobile number")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Building Number Is Required")]
        [Range(1, int.MaxValue, ErrorMessage = "Building Number must be greater than 0")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "City Is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Street Is Required")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 150 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters, numbers, and spaces")]
        public string Street { get; set; } = default!;
    }

    public class HealthRecordViewModel
    {
        [Range(0.1, 300, ErrorMessage = "Height must be greater than 0")]
        public decimal Height { get; set; }

        [Range(0.1, 500, ErrorMessage = "Weight must be greater than 0")]
        public decimal Weight { get; set; }

        [Required(ErrorMessage = "Blood Type Is Required")]
        [StringLength(3, ErrorMessage = "Blood type must be 3 characters or less")]
        public string BloodType { get; set; } = default!;

        public string? Note { get; set; }
    }

    public class MemberIndexViewModel
    {
        public int     Id     { get; set; }
        public string  Name   { get; set; } = default!;
        public string  Email  { get; set; } = default!;
        public string  Phone  { get; set; } = default!;
        public string  Gender { get; set; } = default!;
        public string? Photo  { get; set; }
    }

    public class MemberDetailsViewModel
    {
        public int      Id                  { get; set; }
        public string   Name                { get; set; } = default!;
        public string   Email               { get; set; } = default!;
        public string   Phone               { get; set; } = default!;
        public string   Gender              { get; set; } = default!;
        public DateOnly DateOfBirth         { get; set; }
        public string?  PlanName            { get; set; }
        public string?  MembershipStartDate { get; set; }
        public string?  MembershipEndDate   { get; set; }
        public string   Address             { get; set; } = default!;
        public string?  Photo               { get; set; }
    }

    // ── Plan ViewModels ────────────────────────────────────────────────────────

    public class PlanIndexViewModel
    {
        public int     Id           { get; set; }
        public string  Name         { get; set; } = default!;
        public string  Description  { get; set; } = default!;
        public int     DurationDays { get; set; }
        public decimal Price        { get; set; }
        public bool    IsActive     { get; set; }
    }

    public class PlanDetailsViewModel
    {
        public int     Id           { get; set; }
        public string  Name         { get; set; } = default!;
        public string  Description  { get; set; } = default!;
        public int     DurationDays { get; set; }
        public decimal Price        { get; set; }
        public bool    IsActive     { get; set; }
    }

    public class PlanEditViewModel
    {
        public int    Id          { get; set; }
        public string PlanName    { get; set; } = default!;

        [Required, Range(1, 365)]
        public int DurationDays { get; set; }

        [Required, Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Required, MaxLength(200)]
        public string Description { get; set; } = default!;
    }

    // ── Trainer ViewModels ────────────────────────────────────────────────────

    public class TrainerIndexViewModel
    {
        public int    Id          { get; set; }
        public string Name        { get; set; } = default!;
        public string Email       { get; set; } = default!;
        public string Phone       { get; set; } = default!;
        public string Specialties { get; set; } = default!;
    }

    public class TrainerDetailsViewModel
    {
        public int    Id          { get; set; }
        public string Name        { get; set; } = default!;
        public string Email       { get; set; } = default!;
        public string Phone       { get; set; } = default!;
        public string Gender      { get; set; } = default!;
        public string DateOfBirth { get; set; } = default!;
        public string Specialties { get; set; } = default!;
        public string Address     { get; set; } = default!;
    }

    public class TrainerCreateViewModel
    {
        [Required(ErrorMessage = "Name Is Required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone Number Is Required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be a valid Egyptian mobile number")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Building Number Is Required")]
        [Range(1, 9000, ErrorMessage = "Building Number must be greater than 0")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "City Is Required")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Street Is Required")]
        public string Street { get; set; } = default!;

        [Required(ErrorMessage = "Specialty is required")]
        public Specialties Specialties { get; set; }
    }

    public class TrainerEditViewModel
    {
        public int    Id   { get; set; }
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone Number Is Required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be a valid Egyptian mobile number")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Building Number Is Required")]
        [Range(1, int.MaxValue, ErrorMessage = "Building Number must be greater than 0")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "City Is Required")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Street Is Required")]
        public string Street { get; set; } = default!;

        [Required(ErrorMessage = "Specialty is required")]
        public Specialties Specialties { get; set; }
    }

    // ── Session ViewModels — exactly as instructor provided ───────────────────

    public class SessionViewModel
    {
        public int      Id            { get; set; }
        public string   Description   { get; set; } = default!;
        public int      Capacity      { get; set; }
        public DateTime StartDate     { get; set; }
        public DateTime EndDate       { get; set; }
        public string   TrainerName   { get; set; } = default!;
        public string   CategoryName  { get; set; } = default!;
        public int      AvailableSlots { get; set; }

        // Computed properties
        public string   DateDisplay      => $"{StartDate:MMM dd , yyyy}";
        public string   TimeRangeDisplay => $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";
        public TimeSpan Duration         => EndDate - StartDate;

        public string Status
        {
            get
            {
                if (StartDate > DateTime.Now)
                    return "Upcoming";
                else if (StartDate <= DateTime.Now && EndDate >= DateTime.Now)
                    return "Ongoing";
                else
                    return "Completed";
            }
        }
    }

    public class CreateSessionViewModel
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 500 characters")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Capacity is required")]
        [Range(0, 25, ErrorMessage = "Capacity must be between 0 and 25")]
        public int Capacity { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [Display(Name = "Start Date & Time")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [Display(Name = "End Date & Time")]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Trainer is required")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }
    }

    public class UpdateSessionViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 500 characters")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Start date is required")]
        [Display(Name = "Start Date & Time")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [Display(Name = "End Date & Time")]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Trainer is required")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }
    }

    // ── Home Dashboard ViewModel ──────────────────────────────────────────────

    public class DashboardViewModel
    {
        public int TotalMembers       { get; set; }
        public int ActiveMembers      { get; set; }
        public int TotalTrainers      { get; set; }
        public int UpcomingSessions   { get; set; }
        public int OngoingSessions    { get; set; }
        public int CompletedSessions  { get; set; }
    }

    // ── Account ───────────────────────────────────────────────────────────────

    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = default!;

        public bool RememberMe { get; set; }
    }
}
