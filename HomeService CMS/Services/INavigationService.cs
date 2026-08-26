using System.Collections.Generic;
using System.Threading.Tasks;

namespace HomePro;

public interface INavigationService
{
    Task<List<NavigationItemViewModel>> GetNavigationItems();
}