using KioskServer.DTO;
using System.Text.Json;

namespace KioskServer.Service
{    /// <summary>
     /// json 파일을 읽어 메뉴 데이터를 메모리에 보관하는 서비스 클래스
     /// </summary>
    public class JsonMenuService : IMenuService
    {
        private List<MenuCategoryDTO>? categoriesDTO;
        private Dictionary<string, List<MenuProductDTO>>? productsDTO;

        //서비스 생성시(서버 생성 1회) json 파일을 읽는다.
        public JsonMenuService()
        {
            try
            {
                //menuCategories.json 파일 읽기
                string jsonString = File.ReadAllText("MenuCategories.json");
                //json 키 이름(대소문자)을 C# 속성과 일치 옵션
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                //json을 c# 객체로 변환(json 구조와 일치하는 임시 DTO 클래스 사용)
                var menuDataRoot = JsonSerializer.Deserialize<MenuDataRoot>(jsonString, options);
                if (menuDataRoot != null)
                {
                    categoriesDTO = menuDataRoot.MenuCategories;
                    productsDTO = menuDataRoot.MenuProducts;
                }
                else
                {
                    InitializeEmptyData();
                    Console.WriteLine("ERROR: menuCategories.json 파싱에 실패함.");
                }
            }

            catch (Exception ex)
            {
                //파일 없거나 오류 발생시에는 다음과 같은 처리를 한다.
                InitializeEmptyData();
                Console.WriteLine($"ERROR: menuCategories.json 실패- {ex.Message}");
            }
        }
        
        public Task<List<MenuCategoryDTO>?> GetCategoriesASync()
        {
            return Task.FromResult(categoriesDTO);
        }

        public Task<List<MenuProductDTO>> GetProductsByCategoryIdASync(string categoryId)
        {
            productsDTO.TryGetValue(categoryId, out var products);
            var result = products ?? new List<MenuProductDTO>();
            return Task.FromResult(result);
        }

        private void InitializeEmptyData()
        {
            categoriesDTO = new List<MenuCategoryDTO>();
            productsDTO = new Dictionary<string, List<MenuProductDTO>>();
        }

        /// <summary>
        /// json의 최상위 구조와 일치하는 내부 DTO 클래스
        /// </summary>
        private class MenuDataRoot
        {
            public List<MenuCategoryDTO>? MenuCategories { get; set; }
            public Dictionary<string, List<MenuProductDTO>>? MenuProducts { get; set; }

        }
    }
}
