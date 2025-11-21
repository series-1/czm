using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModels.RFIDModels;


namespace ViewModels.GlobalData
{
    public class Model
    {
        public static RFIDModels.Model RFIDModel {  get; set; }=new RFIDModels.Model();
        public static RFIDModels.RinseUpdate RinseUpdateModel { get; set; } = new RFIDModels.RinseUpdate();

        public static RFIDModels.PressUpdate PressUpdateModel { get; set; } = new RFIDModels.PressUpdate();
    }
}
