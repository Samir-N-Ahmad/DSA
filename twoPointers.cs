public class TwoPointers{

     public static int[] Merge(int[] nums1, int m, int[] nums2, int n) {
        

        int[m+n] result;
        int i = 0;
        int j  = m;
        int index =0;
        while(index < m+n){
            if(nums1[i] < nums2[j]){
                result[index] = nums1[i];
                i++;
                index++;
                continue;
            }
              if(nums1[i] > nums2[j]){
                result[index] = nums1[j];
                j++;
                index++;
                continue;
            }
              if(nums1[i] == nums2[j]){
                result[index] = nums1[i];
                result[index + 1] = nums1[j];
                j++;
                i++;
                index+=2;
            }
        }

        return result;
    } 
}