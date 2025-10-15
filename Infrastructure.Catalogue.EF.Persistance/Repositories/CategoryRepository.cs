using Catalogue.Domain.Category;
using Catalogue.Domain.Models;
using Catalogue.Domain.Product;
using Catalogue.DomainServiceContract.Services;
using Framework.Domain.BaseModel;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Catalogue.EF.Persistence.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly CatalogueContext db;
 
        public CategoryRepository(CatalogueContext db)
        {

            this.db = db;

        }

        public async Task<OperationResult> AssignFeatureToCategory(int CategoryID, int FeatureID)
        {
            OperationResult op = new OperationResult("Assign_Feature_To_Category");
            try
            {
                CategoryFeature cf = new CategoryFeature { CategoryID = CategoryID, FeatureID = FeatureID };
                db.CategoryFeatures.Add(cf);
                await db.SaveChangesAsync();
                return op.ToSuccess("Add Successfully",cf.CategoryFeatureID);
            }
            catch (Exception ex)
            {
                return op.ToFail("AssignFeatureToCategory Failed");
                
            }

        }

        public async Task<OperationResult> DeleteCategory(int CategoryID)
        {
            OperationResult op = new OperationResult("Remove Category");

            try
            {
                var cat = await db.Categories.FirstOrDefaultAsync(X => X.CategoryID == CategoryID);
                if (cat == null)
                {
                    return op.ToFail("Invalid CategoryID", CategoryID);
                }
                db.Categories.Remove(cat);
                await db.SaveChangesAsync();
                return op.ToSuccess("Category Removed", CategoryID);
            }
            catch (Exception ex)
            {
                return op.ToFail("Category Remove Failed " + ex.Message, CategoryID);
                
            }
        }

        public async Task<bool> ExistCategoryName(string categoryName)
        {
            return await db.Categories.AnyAsync(x=> x.CategoryName == categoryName);
        }

        public  async Task<bool> ExistSlug(string slug)
        {
                        return await db.Categories.AnyAsync(x=> x.Slug == slug);

        }

        public async Task<CategoryUpdateModel> GetCategory(int CategoryID)
        {
            var c = await db.Categories.FirstOrDefaultAsync(x=>x.CategoryID== CategoryID);
            if (c!=null)
            {
                CategoryUpdateModel cat = new CategoryUpdateModel
                {
                    CategoryID = CategoryID
           ,
                    CategoryDescription = c.CategoryDescription
           ,
                    CategoryName = c.CategoryName
           ,
                    Lineage = c.Lineage
           ,
                    ParentID = c.ParentID
           ,
                    Depth = c.Depth ?? 0
                };
                return cat;
            }
            else
            {
                return new CategoryUpdateModel();
            }
           
        }

        public async Task<int> GetChildeCount(int CategoryID)
        {
            return await  db.Categories.CountAsync(x=>x.ParentID== CategoryID);
        }

        public async Task<int> GetProductCount(int CategoryID)
        {
            return await db.Products.CountAsync(x=>x.CategoryID == CategoryID);
        }

        public async Task<OperationResult> RemoveFeatureFromCategory(int CategoryFeatureID)
        {
            OperationResult op = new OperationResult("RemoveFeatureFromCategory");
            try
            {
                CategoryFeature cf = await db.CategoryFeatures.FirstOrDefaultAsync(x=>x.CategoryFeatureID== CategoryFeatureID);
                db.CategoryFeatures.Remove(cf);
                await db.SaveChangesAsync();
                return op.ToSuccess("RemoveFeatureFromCategory Successfully", cf.CategoryFeatureID);
            }
            catch (Exception ex)
            {
                return op.ToFail("RemoveFeatureFromCategory Failed");

            }
        }

        public async Task<CategoryListComplexResult> Search(CategorySearchModel sm)
        {
            var r = new CategoryListComplexResult();
            
            
            var q = from c in db.Categories select c;

            if (!string.IsNullOrEmpty(sm.txt))
            {
                q = q.Where(x => x.CategoryName.Contains(sm.txt) || x.CategoryDescription.Contains(sm.txt));
            }
            if (sm.ParentID !=null)
            {
                q = q.Where(x => x.ParentID == sm.ParentID);

            }
            var q2 = from cat in q select new CategoryListItem 
            {
                CategoryID =   cat.CategoryID,
                CategoryName = cat.CategoryName,
                ProductCount = cat.Products.Count()
            };
            sm.RecordCount = await q2.CountAsync();
           
            q2 = q2.OrderByDescending(x => x.CategoryID).Skip(sm.PageIndex * sm.PageSize).Take(sm.PageSize);
            r.Categories = await q2.ToListAsync();
            r.SearchModel = sm;
            return r;




        }

        public async Task<bool> ExistCategoryFeature(int CategoryID, int FeatureID)
        {
            return await db.CategoryFeatures.AnyAsync(x => x.CategoryID == CategoryID && x.FeatureID == FeatureID);
        }

        public async Task<bool> HasChildCategory(int CategoryID)
        {
            return await db.Categories.AnyAsync(x=>x.ParentID == CategoryID);
        }

        public async Task<bool> HasProduct(int CategoryID)
        {
            return await db.Products.AnyAsync(x=>x.CategoryID== CategoryID);
        }

        public async Task<bool> AsignedCurrentSlugToAnotherCategory(int CategoryID, string Slug)
        {
            return await db.Categories.AnyAsync(c=>c.CategoryID!= CategoryID && c.Slug== Slug);
        }

        public async Task<bool> AsignedCurrentCategoryNameToAnotherCategory(int CategoryID, string CategoryName)
        {
            return await db.Categories.AnyAsync(c => c.CategoryID != CategoryID && c.CategoryName == CategoryName);
        }

        public async Task<bool> SetLineAge(int CategoryID, string Lineage,int Depth)
        {
            try
            {
                var c = await db.Categories.FirstOrDefaultAsync(x => x.CategoryID == CategoryID);
                c.Lineage = Lineage;
                c.Depth = Depth;
                await db.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }

        }


        


        //public async Task<int?> GetMaxDepthByLineageAsync(int CategoryId)
        //{
        //    var node = await db.Categories.FirstOrDefaultAsync(x => x.CategoryID == CategoryId);
        //    if (node == null) return null;
        //    string lineagePrefix = node.Lineage;

        //    var sql = @"
        //    WITH RecursiveCTE AS (
        //        -- گره‌های مطلع با شرط شروع lineage
        //        SELECT
        //            CategoryID,
        //            ParentID,
        //            Depth,
        //            Lineage
        //        FROM Category
        //        WHERE Lineage LIKE @LineagePrefix + '%'

        //        UNION ALL

        //        -- فرزندان
        //        SELECT
        //            c.CategoryID,
        //            c.ParentID,
        //            c.Depth,
        //            c.Lineage
        //        FROM Category AS c
        //        INNER JOIN RecursiveCTE AS r ON c.ParentID = r.CategoryID
        //    )
        //    SELECT 
        //        CategoryID,
        //        ParentID,
        //        CategoryName,
        //        Lineage,
        //        Depth AS DepthRelative
        //    FROM RecursiveCTE";

        //    var param = new SqlParameter("@LineagePrefix", lineagePrefix);

        //    // استفاده از مدل موقتی که DepthRelative را نگه می‌دارد
        //    var leafLevelCats = await db.CategoryWithLevels
        //        .FromSqlRaw(sql, param)
        //        .AsNoTracking()
        //        .ToListAsync();
        //    var result=from cat in leafLevelCats 
        //    return result?.DepthRelative;
        //}

        public List<CategoryWithLevels> GetAllChildWithRelativeLevels(int CategoryID)
        {
            string str = @$";WITH CatTree AS (
    -- ریشه
    SELECT 
        c.CategoryID,
        c.ParentID,
        c.CategoryName,
        c.Lineage,
        1 AS DepthRelative
    FROM dbo.Categories AS c
    WHERE c.CategoryID = {CategoryID.ToString()}

    UNION ALL

    -- فرزندان
    SELECT 
        ch.CategoryID,
        ch.ParentID,
        ch.CategoryName,
        ch.Lineage,
        p.DepthRelative + 1
    FROM dbo.Categories AS ch
    JOIN CatTree AS p
        ON ch.ParentID = p.CategoryID
)
SELECT 
    CategoryID,
    ParentID,
    CategoryName,
    Lineage,
    DepthRelative
FROM CatTree
-- اگر فقط بچه‌ها را می‌خواهی (بدون خود ریشه):
ORDER BY DepthRelative, CategoryName
OPTION (MAXRECURSION 4);";

            var records =  db.CategoryWithLevels
      .FromSqlRaw(str)
      .AsNoTracking()
      .ToList();
            return records;
        }
        public Category ToDBModel(CategoryAddModel category)
        {
            return new Category
            {
                CategoryDescription = category.CategoryDescription,
                CategoryName = category.CategoryName,
                Lineage = string.Empty,
                Depth = category.Depth,
                ParentID = category.ParentID ?? null
            };
        }
        public async Task<OperationResult> AddNewCategory(CategoryAddModel category)
        {
            OperationResult op = new OperationResult("Add_New_Category");
            using var transaction = await db.Database.BeginTransactionAsync();
            try
            {
                var cat = ToDBModel(category);
                db.Categories.Add(cat);
                await db.SaveChangesAsync();

                cat.Lineage =await CalculateLineage(cat);
                db.Categories.Update(cat);
                await db.SaveChangesAsync();

                await transaction.CommitAsync();
                return op.ToSuccess("Category Added Successfully", cat.CategoryID);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return op.ToFail("Category Added Failed " + ex.Message);
            }
        }
        public async Task<int> GetChildNodeLevels(int CategoryID)
        {
            var oldNodeParent = await db.Categories.FirstOrDefaultAsync(x => x.CategoryID == CategoryID);

            if (oldNodeParent == null)
            {
                return 0;
            }
            var lineage = oldNodeParent.Lineage;
            var depth = oldNodeParent.Depth ?? 0;
            var maxChildDepth = await db.Categories
                .Where(x => x.Lineage.StartsWith(lineage))
                .MaxAsync(x => x.Depth) ?? 0;

            int childLevelDepth = maxChildDepth - depth;

            return childLevelDepth;

        }
        public async Task<OperationResult> UpdateNewCategory(CategoryUpdateModel category)
        {
            OperationResult op = new OperationResult("UpdateNewCategory");
            using var transaction = await db.Database.BeginTransactionAsync();
            try
            {
                Category c = await db.Categories.FirstOrDefaultAsync(x => x.CategoryID == category.CategoryID);
                c.CategoryDescription = category.CategoryDescription;
                c.CategoryName = category.CategoryName;
                c.ParentID = category.ParentID;
                c.Depth = category.Depth;

                await db.SaveChangesAsync();

                c.Lineage =await CalculateLineage(c);

                db.Categories.Update(c);
                await db.SaveChangesAsync();

                await transaction.CommitAsync();
                return op.ToSuccess("Update Successfully", c.CategoryID);
            }
            catch
            {
                await transaction.RollbackAsync();
                return op.ToFail("Update Failed", category.CategoryID);
            }
        }
        public async Task<string> CalculateLineage(Category cat)
        {
            string lineage = string.Empty;

            if (cat.ParentID == null || cat.ParentID==0)
            {
                lineage = cat.CategoryID.ToString() + ",";
            }
            
            var parent=await db.Categories.FirstOrDefaultAsync(x => x.CategoryID == cat.ParentID);
            lineage = (parent.Lineage + (cat.CategoryID.ToString())) + ",";
            
            return lineage;
        }
        public async Task<OperationResult> AssignLineAgeAndDepthToCategory(int CategoryID)
        {
            OperationResult op = new OperationResult("AssignLineAgeAndDepthToCategory");
            try
            {
                var cat = await db.Categories.FirstOrDefaultAsync(x => x.CategoryID == CategoryID);
                cat.Lineage = await CalculateLineage(cat);
                cat.Depth = cat.Lineage.Count(c => c == ',');
                await db.SaveChangesAsync();
                return op.ToSuccess("assigning lineages and depth was successfull", CategoryID);
            }
            catch (Exception ex)
            {
                return op.ToFail("assigning lineages and depth went wrong" + ex.Message, CategoryID);
            }
        }
        public async Task<List<int>> GetChildren(int CategoryID)
        {
            var catIds = new List<int>();
            var node = await db.Categories.FirstOrDefaultAsync(x => x.CategoryID == CategoryID);
            catIds = await db.Categories.Where(x => x.Lineage.StartsWith(node.Lineage)).Select(x => x.CategoryID).ToListAsync();
            return catIds;
        }
        
    }
}
