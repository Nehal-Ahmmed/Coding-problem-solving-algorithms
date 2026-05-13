#include<stdio.h>
// void reverse(int arr[]){
//     int i=0;
//     int j=6;
//     while(i<j){
//         int temp=arr[i];
//         arr[i]=arr[j];
//         arr[j]=temp;
//         i++;
//         j--;
//     }
//     return;
// }

int main(){
    int arr[7]={1,2,3,4,5,6,7};
//     int brr[7];
//     for(int i=0; i<=6; i++){
//         brr[i]=arr[6-i];
//     }
//     for(int j=0; j<=6; j++){
//         arr[j]=brr[j];
//     }
//     for(int k=0; k<=6; k++){
//         printf("%d ",arr[k]);
//     }
//     return 0;
//reverse(arr);
    for(int i=0; i<=2; i++){
        int temp=arr[i];
        arr[i]=arr[6-i];
        arr[6-i]=temp;
    }

for(int j=0; j<=6; j++){
    printf("%d ",arr[j]);
}
return 0; 
}