using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IHoopState
{
   void Handle(HoopController controller);
}
