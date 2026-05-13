#include <iostream>
#include <vector>
#include <algorithm>
#include <cmath>

using namespace std;

void solve() {
    int n;
    if (!(cin >> n)) return;
    vector<int> neg_numbers; 
    vector<int> pos_numbers; 
    vector<int> zeroes;      

    for (int i = 0; i < n; ++i) {
        int val;
        cin >> val;
        if (val < 0) {
            neg_numbers.push_back(val);
        } else if (val > 0) {
            pos_numbers.push_back(val);
        } else {
            zeroes.push_back(val);
        }
    }

   
    vector<int> S1; 
    vector<int> S2; 
    vector<int> S3; 

    S1.push_back(neg_numbers.back());
    neg_numbers.pop_back();

    S2 = pos_numbers;

    
    if (S2.empty()) {
        S2.push_back(neg_numbers.back());
        neg_numbers.pop_back();

        S2.push_back(neg_numbers.back());
        neg_numbers.pop_back();
    }

    S3 = zeroes;


    for (int val : neg_numbers) {
        S3.push_back(val);
    }

    cout << S1.size();
    for (int val : S1) {
        cout << " " << val;
    }
    cout << endl;

   
    cout << S2.size();
    for (int val : S2) {
        cout << " " << val;
    }
    cout << endl;

    
    cout << S3.size();
    for (int val : S3) {
        cout << " " << val;
    }
    cout << endl;
}

int main() {

    solve(); 
    return 0;
}