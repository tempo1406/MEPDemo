namespace MEPDemo.Models
{
    public class MEPOptions
    {
        public bool Create3DView { get; set; }
        public bool CreateSheet { get; set; }
        public bool GenerateStatistics { get; set; }
        public bool ColorizeBySystemType { get; set; }
        public bool CreateViewPerSystemType { get; set; }

        public MEPOptions()
        {
            Create3DView = true;
            CreateSheet = true;
            GenerateStatistics = true;
            ColorizeBySystemType = true;
            CreateViewPerSystemType = false;
        }
    }
}
