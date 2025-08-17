namespace Company.ViewModels.Employee
{
    public class PaginatedEmployeeViewModel
    {
        public required IEnumerable<EmployeeViewModel> Emoployees { get; set; }
        public int TotalCount { get; set; } //30p
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    }
}
