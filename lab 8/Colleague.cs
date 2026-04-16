using System;
using System.Collections.Generic;
using System.Text;

namespace lab_8
{
    public abstract class Colleague
    {
        protected IMediator Mediator;
        
        public void SetMediator(IMediator mediator)
        {
            Mediator = mediator;
        }
    }
}
