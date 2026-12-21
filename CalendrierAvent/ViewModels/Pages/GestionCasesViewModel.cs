using CalendrierAvent.Data.Data;
using CalendrierAvent.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalendrierAvent.ViewModels.Pages
{
    public class GestionCasesViewModel
    {
        private readonly ICaseDataProvider _caseDataProvider;

        public GestionCasesViewModel(ICaseDataProvider caseDataProvider)
        {
            _caseDataProvider = caseDataProvider;
        }

        public void ChargerDonnees()
        {
           
            
        }

        
    }
}
