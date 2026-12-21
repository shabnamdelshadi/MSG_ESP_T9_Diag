#ifndef __ESP_T9_DIAG_H
#define __ESP_T9_DIAG_H

#include "rayanmessage.h"
#include "Algorithm.h"

class ESP_T9_Diag : public BaseAlgorithm
{
public:
	virtual bool InternalSwitchCase(CommandAdorner* Command);
	const static u16 Class_ID;
	ESP_T9_Diag(void);
	~ESP_T9_Diag(void);
  
  bool VIN(CommandAdorner* Command);
  bool WriteFeatureCode(CommandAdorner* Command);
  bool InstalDate(CommandAdorner* Command);
  bool fillingStatus(CommandAdorner* Command);
  bool Keyboard_Actuator(CommandAdorner* Command);

private:
bool delay_exitsuported(u32 delay, char* msg, bool show_timer);	
};
#endif //__ESP_T9_Diag_H
