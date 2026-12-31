using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows;
using CogVision;
using ImageDisplayPlus;

namespace VisionBase
{
    [Serializable]
    public class cAssignIndexesParameters
    {
        public System.Drawing.Size CountXY;
        public sPointD FirstProductPt;
        public sPointD PitchProduct;
        public sPointD SizeProduct;
        public System.Drawing.Size CropSize;
        public int SearchCount = 8;


        public static cIndexResult[] AssignIndexes(int pStartIndex, IEnumerable<CogVision.sPMAlignDetectResult> pResult, cAssignIndexesParameters pIndexesParameter)
        {
            var resultList = pResult.OrderByDescending(p => p.X).ThenBy(p => p.Y).ToArray();

            var finalRowList = new List<cIndexResult>();

            if (!resultList.Any()) return null;


            System.Drawing.Size count = pIndexesParameter.CountXY;
            sPointD firstProductPt = pIndexesParameter.FirstProductPt;
            sPointD sizeProduct = pIndexesParameter.SizeProduct;
            sPointD pitchProduct = pIndexesParameter.PitchProduct;
            double offsetX = 0;
            double offsetY = 0;
            //double targetX = firstProductPt.X - (pitchProduct.X * x);
            //var matchedItemsX = resultList.Where(p => p.X >= targetX - sizeProduct.X / 3 && p.X <= targetX + sizeProduct.X / 3).ToArray();


            int index = pStartIndex;
            // 1번 방부터 정해진 개수만큼 루프를 돕니다.
            for (int x = 0; x < count.Width; x++)
            {
                // 각 방 번호(i)가 위치해야 할 이론상의 X 좌표 계산
                double targetOrgX = firstProductPt.X - (pitchProduct.X * x);

                double targetX = targetOrgX + offsetX;
                double marginX = x == 0 ? sizeProduct.X / 2 : sizeProduct.X / 3;
                double marginY = sizeProduct.Y / 4;

                var matchedItemsX = resultList.Where(p => p.X >= targetX - marginX && p.X <= targetX + marginX).ToArray();

                if (matchedItemsX.Any() == false)
                {
                    matchedItemsX = resultList.Where(p => p.X >= targetX - marginX * 1.2 && p.X <= targetX + marginX * 1.2).ToArray();
                }

                if (matchedItemsX.Any())
                {

                    for (int y = 0; y < count.Height; y++)
                    {
                        double targetY = firstProductPt.Y + (pitchProduct.Y * y);

                        if (y > 0) targetY = targetY + offsetY;


                        var matchedItemsY = matchedItemsX.Where(p => p.Y >= targetY - marginY && p.Y <= targetY + marginY);

                        if (sizeProduct.Y == 0 && matchedItemsX.Length == 1) matchedItemsY = matchedItemsX;
                        if (matchedItemsY.Any())
                        {
                            sPMAlignDetectResult result = matchedItemsY.First();
                            finalRowList.Add(new cIndexResult
                            {
                                Index = index++,
                                Result = result,
                                CheckRect = new RectangleF((float)targetX - (float)marginX, (float)targetY - (float)marginY, (float)marginX * 2, (float)marginY * 2)
                            });

                            offsetX = result.X - targetOrgX;
                            offsetY = result.Y - targetY;
                        }
                        else
                        {
                            finalRowList.Add(new cIndexResult
                            {
                                Index = index++,
                                Result = new CogVision.sPMAlignDetectResult(),
                                CheckRect = new RectangleF((float)targetX - (float)marginX, (float)targetY - (float)marginY, (float)marginX * 2, (float)marginY * 2)
                            }); 
                        }
                    }
                }
                else
                {
                    for (int y = 0; y < count.Height; y++)
                    {
                        double targetY = firstProductPt.Y + (pitchProduct.Y * y);

                        finalRowList.Add(new cIndexResult
                        {
                            Index = index++,
                            Result = new CogVision.sPMAlignDetectResult(),
                             CheckRect = new RectangleF((float)targetX - (float)marginX, (float)targetY - (float)marginY, (float)marginX * 2, (float)marginY * 2)
                        }); ;
                    }
                }
            }

            return finalRowList.OrderByDescending(p => p.Index).ToArray();
        }

        public static System.Drawing.Size GetCount(IEnumerable<CogVision.sPMAlignDetectResult> pResult)
        {
            if (!pResult.Any())
            {
                return new System.Drawing.Size();
            }

            double diffThreshold = 100.0;

            var xSorted = pResult.Select(p => p.X).OrderBy(x => x).ToList();
            int xGroupCount = 1;

            for (int i = 0; i < xSorted.Count - 1; i++)
            {
                if (Math.Abs(xSorted[i + 1] - xSorted[i]) > diffThreshold)
                {
                    xGroupCount++;
                }
            }

            var ySorted = pResult.Select(p => p.Y).OrderBy(y => y).ToList();
            int yGroupCount = 1;

            for (int i = 0; i < ySorted.Count - 1; i++)
            {
                if (Math.Abs(ySorted[i + 1] - ySorted[i]) > diffThreshold)
                {
                    yGroupCount++;
                }
            }

            return new System.Drawing.Size(xGroupCount, yGroupCount);

        }

        public static sPointD GetPitch(IEnumerable<CogVision.sPMAlignDetectResult> pResult, System.Drawing.Size pCount)
        {
            double averagePitchX = 0.0;
            double averagePitchY = 0.0;

            if (pCount.Width > 1)
            {
                double minX = pResult.Min(p => p.X);
                double maxX = pResult.Max(p => p.X);
                averagePitchX = (maxX - minX) / (pCount.Width - 1);
            }
            else
            {
                averagePitchX = 0.0;
            }

            if (pCount.Height > 1)
            {
                double minY = pResult.Min(p => p.Y);
                double maxY = pResult.Max(p => p.Y);
                averagePitchY = (maxY - minY) / (pCount.Height - 1);
            }
            else
            {
                averagePitchY = 0.0;
            }

            return new sPointD(averagePitchX, averagePitchY);
        }
    }
}
