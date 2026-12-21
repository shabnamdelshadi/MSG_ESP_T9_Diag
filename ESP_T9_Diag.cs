using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using USILogicLayer.Protocol;
using Extensions.ByteArrayExtensions;
using DataAccessLayer;
using System.Threading;
using System.IO;
using Extensions.Loggers;
using USILogicLayer.Algorithms.Algorithm_Forms;
using System.Diagnostics;
using USILogicLayer.Algorithms;


namespace USILogicLayer.Algorithms
{
    public class ESP_T9_Diag : Algorithm
    {
        public ESP_T9_Diag(RayanDataModelDataSet.ECURow ECU, LogicManager logicManager)
                                                                            : base(ECU, logicManager)
        {
            Messages["ESP_T9_Diag_Canceled", Language.English] = "Operation canceled by user.";
            Messages["ESP_T9_Diag_Canceled", Language.Farsi] = "عملیات توسط کاربر لغو شد";

            Messages["ESP_T9_Diag_EnterDate", Language.English] = " EnterDate ";
            Messages["ESP_T9_Diag_EnterDate", Language.Farsi] = " تاریخ را وارد کنید ";

            Messages["ESP_T9_Diag_ECU_done", Language.English] = " Operation done ";
            Messages["ESP_T9_Diag_ECU_done", Language.Farsi] = " مقادیر وارد شده به درستی ثبت شد ";

            Messages["ESP_T9_Diag_OperationFailed", Language.English] = " Operation failed! ";
            Messages["ESP_T9_Diag_OperationFailed", Language.Farsi] = " عملیات با موفقیت انجام نشد! ";

            Messages["ESP_T9_Diag_tryagain", Language.English] = "Try again later";
            Messages["ESP_T9_Diag_tryagain", Language.Farsi] = "در فرصتی دیگر دوباره تلاش نمایید";

            Messages["ESP_T9_Diag_tryagain1", Language.English] = " The engine must be off and the ignition on. If you do not have sufficient information, refrain from doing this.";
            Messages["ESP_T9_Diag_tryagain1", Language.Farsi] = " موتور خاموش و سوییچ باز باشد. در صورت نداشتن اطلاعات کافی از انجام این کار خودداری کنید";

            Messages["ESP_T9_Diag_tryagain2", Language.English] = " Perform the operation only when the ECU is raw (unlocked). Otherwise, the check engine light may turn on. The engine must be off and the ignition on.";
            Messages["ESP_T9_Diag_tryagain2", Language.Farsi] = " تنها در صورتی عملیات را انجام دهید که ایسیو خام باشد. در غیر این صورت ممکن است چراغ چک روشن شود. موتور خاموش و سوییچ باز باشد";

            Messages["ESP_T9_Diag_Preconditions_Idle", Language.English] = "Engine must be running at idle. Coolant temperature must be above 60°C and at least 10 seconds must have passed since start. Other electrical loads must be off.";
            Messages["ESP_T9_Diag_Preconditions_Idle", Language.Farsi] = "موتور روشن و در دور آرام باشد. دمای مایع خنک‌کننده (آب) بالای 60 درجه سانتی‌گراد باشد و 10 ثانیه از استارت گذشته باشد. سایر بارهای الکتریکی خاموش باشند.";

            Messages["ESP_T9_Diag_CoolantTempAbove60", Language.English] = "Coolant temperature must be above 60°C.";
            Messages["ESP_T9_Diag_CoolantTempAbove60", Language.Farsi] = "دمای مایع خنک کننده باید بالای 60 درجه سانتی‌گراد باشد.";

            Messages["ESP_T9_Diag_EngineRunCycles", Language.English] = "The engine will run 2 to 5 times at 1300 to 4500 RPM. At the end, it will vibrate at about 4500 RPM.";
            Messages["ESP_T9_Diag_EngineRunCycles", Language.Farsi] = "موتور 2 تا 5 بار در دور 1300 تا 4500 کار خواهد کرد. در انتها در حدود 4500 دچار لرزش می‌شود.";

            Messages["ESP_T9_Diag_AcceleratorPedalTest", Language.English] = "Press the accelerator pedal quickly to the end. If engine speed exceeds 5000 RPM, release the pedal and check the cause.";
            Messages["ESP_T9_Diag_AcceleratorPedalTest", Language.Farsi] = "پدال گاز را سریع تا انتها فشار دهید. اگر دور موتور از 5000 رد شد، پدال را رها کنید و علت را بررسی کنید.";

            Messages["ESP_T9_Diag_ClearFaultsAndVerify1336", Language.English] = "Turn off the vehicle, then start it after 15 seconds and clear the fault codes. If fault 1336 has been cleared, the process is complete.";
            Messages["ESP_T9_Diag_ClearFaultsAndVerify1336", Language.Farsi] = "خودرو را خاموش کنید و پس از 15 ثانیه روشن کنید، سپس خطاها را پاک کنید. اگر خطای 1336 پاک شده باشد، فرایند کامل است.";

            Messages["ESP_T9_Diag_InputRange", Language.English] = "Enter a value in the range of 0 to 45.";
            Messages["ESP_T9_Diag_InputRange", Language.Farsi] = "مقدار را در بازه 0 تا 45 وارد کنید.";

            Messages["ESP_T9_Diag_InputRange1", Language.English] = "Enter a value in the range of 0 to 20.";
            Messages["ESP_T9_Diag_InputRange1", Language.Farsi] = "مقدار را در بازه 0 تا 20 وارد کنید.";

            Messages["ESP_T9_Diag_InputRange2", Language.English] = "Enter a value in the range of 0 to 60.";
            Messages["ESP_T9_Diag_InputRange2", Language.Farsi] = "مقدار را در بازه 0 تا 60 وارد کنید.";

            Messages["ESP_T9_Diag_InputRange3", Language.English] = "Enter a value in the range of 0 to 100.";
            Messages["ESP_T9_Diag_InputRange3", Language.Farsi] = "مقدار را در بازه 0 تا 100 وارد کنید.";

            Messages["ESP_T9_Diag_InputRange4", Language.English] = "Enter a value in the range of 0 to 3187.";
            Messages["ESP_T9_Diag_InputRange4", Language.Farsi] = "مقدار را در بازه 0 تا 3187 وارد کنید.";

            Messages["ESP_T9_Diag_InputRange5", Language.English] = "Enter a value in the range of 0 to 38400.";
            Messages["ESP_T9_Diag_InputRange5", Language.Farsi] = "مقدار را در بازه 0 تا 38400 وارد کنید.";
        }
    }
}