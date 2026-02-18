using Restaurant.Models;

namespace Restaurant.ViewModels
{
    public class DataModel
    {
        public List<MasterMenu> ListMasterMenu {  get; set; }
        public List<MasterSlider> ListMasterSlider {  get; set; }
        public SystemSetting SystemSetting {  get; set; }
        public List<MasterWhatPeopleSay> ListMasterWhatPeopleSay {  get; set; }
        public List<MasterOffer> ListMasterOffer {  get; set; }
        public List<MasterItemMenu> ListMasterItemMenu { get; set; }
        public List<MasterSponser> ListMasterSponser { get; set; }
        public List<MasterSocialMedia> ListMasterSocialMedia { get; set; }
        public List<MasterWorkingHours> ListMasterWorkingHours { get; set; }
        public List<MasterServices> ListMasterServices { get; set; }
        public List<MasterCategoryMenu> ListMasterCategoryMenu { get; set; }
        public MasterItemMenu SelectedItemMenu { get; set; }
        public TransactionBookTable TransactionBookTable { get; set; }
        public TransactionNewsletter TransactionNewsletter { get; set; }
        public TransactionContactUs TransactionContactUs { get; set; }


    }
}
